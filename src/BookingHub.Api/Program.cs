using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using BookingHub.Api.Auth;
using BookingHub.Api.Errors;
using BookingHub.Api.Localization;
using BookingHub.Api.OpenApi;
using BookingHub.Api.Validation;
using BookingHub.Application;
using BookingHub.Application.Common;
using BookingHub.Infrastructure;
using BookingHub.Infrastructure.Persistence;
using BookingHub.Infrastructure.Seeding;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace BookingHub.Api
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
            ConfigureServices(builder);

            WebApplication app = builder.Build();
            ConfigurePipeline(app);

            await InitializeDatabaseAsync(app);
            await app.RunAsync();
        }

        private static void ConfigureServices(WebApplicationBuilder builder)
        {
            builder.Services.AddApplication();
            builder.Services.AddInfrastructure(builder.Configuration);

            builder.Services.AddHttpContextAccessor();
            builder.Services.AddScoped<ICurrentUser, HttpCurrentUser>();
            builder.Services.AddAuthorization();
            builder.Services.AddAuthRateLimiter(builder.Configuration);

            builder.Services
                .AddControllers(options => options.Filters.Add<ValidationFilter>())
                .AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

            builder.Services.AddProblemDetails(
                options => options.CustomizeProblemDetails = ProblemDetailsLocalizer.LocalizeTitle);
            builder.Services.AddExceptionHandler<DomainExceptionHandler>();
            builder.Services.AddOpenApi(options =>
            {
                options.AddDocumentTransformer<BearerSecurityTransformer>();
                options.AddOperationTransformer<LanguageHeaderTransformer>();
            });
            builder.Services.AddHealthChecks().AddDbContextCheck<BookingDbContext>();
        }

        private static void ConfigurePipeline(WebApplication app)
        {
            // goes first, so that the error responses are localized too
            app.UseApiLocalization();
            app.UseExceptionHandler();
            app.UseStatusCodePages();

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
                app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "BookingHub API"));
            }

            app.UseRateLimiter();
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapStaticAssets();
            app.MapControllers();
            app.MapHealthChecks("/health");

            // unknown API addresses stay 404, all the others are pages of the site
            app.MapFallback("/api/{**path}", () => Results.NotFound());
            app.MapFallbackToFile("index.html");
        }

        private static async Task InitializeDatabaseAsync(WebApplication app)
        {
            await using AsyncServiceScope scope = app.Services.CreateAsyncScope();
            DatabaseInitializer initializer = scope.ServiceProvider.GetRequiredService<DatabaseInitializer>();
            await initializer.InitializeAsync(CancellationToken.None);
        }
    }
}
