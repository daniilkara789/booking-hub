using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Xunit;

namespace BookingHub.IntegrationTests
{
    public sealed class WebSiteTests : IClassFixture<ApiFactory>
    {
        private readonly ApiFactory _factory;

        public WebSiteTests(ApiFactory factory)
        {
            _factory = factory;
        }

        [Theory]
        [InlineData("/api/unknown")]
        [InlineData("/api/bookings/unknown/address")]
        public async Task UnknownApiAddressIsNotReplacedWithThePageAsync(string url)
        {
            using HttpClient client = _factory.CreateClient();
            using HttpResponseMessage response = await client.GetAsync(url);

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
            Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        }

        [Theory]
        [InlineData("/")]
        [InlineData("/book")]
        [InlineData("/admin/organizations")]
        public async Task PagesOfTheSiteAreServedByTheApiAsync(string url)
        {
            using HttpClient client = _factory.CreateClient();
            using HttpResponseMessage response = await client.GetAsync(url);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            Assert.Contains("blazor.webassembly", await response.Content.ReadAsStringAsync());
        }
    }
}
