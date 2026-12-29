using System;
using System.Globalization;
using System.Net.Http;
using System.Threading.Tasks;
using BookingHub.Web.Api;
using BookingHub.Web.Auth;
using BookingHub.Web.Localization;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.DependencyInjection;

namespace BookingHub.Web
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            WebAssemblyHostBuilder builder = WebAssemblyHostBuilder.CreateDefault(args);
            builder.RootComponents.Add<App>("#app");
            builder.RootComponents.Add<HeadOutlet>("head::after");

            builder.Services.AddLocalization();
            builder.Services.AddAuthorizationCore();
            builder.Services.AddScoped<LanguageService>();
            builder.Services.AddScoped<SessionAuthenticationStateProvider>();
            builder.Services.AddScoped<AuthenticationStateProvider>(
                provider => provider.GetRequiredService<SessionAuthenticationStateProvider>());
            builder.Services.AddScoped(_ => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
            builder.Services.AddScoped<ApiClient>();

            WebAssemblyHost host = builder.Build();

            // the culture must be set before the start, the texts are loaded only once
            CultureInfo culture = await host.Services.GetRequiredService<LanguageService>().LoadAsync();
            CultureInfo.DefaultThreadCurrentCulture = culture;
            CultureInfo.DefaultThreadCurrentUICulture = culture;

            await host.RunAsync();
        }
    }
}
