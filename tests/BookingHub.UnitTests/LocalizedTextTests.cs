using System.Globalization;
using BookingHub.Domain.Localization;
using Xunit;

namespace BookingHub.UnitTests
{
    public sealed class LocalizedTextTests
    {
        [Theory]
        [InlineData("ru", "Barbershop", "Barber (ru)")]
        [InlineData("en", "Barbershop", "Barbershop")]
        [InlineData("en-US", "Barbershop", "Barbershop")]
        [InlineData("en", null, "Barber (ru)")]
        [InlineData("en", "", "Barber (ru)")]
        public void MissingTranslationFallsBackToRussian(string culture, string? english, string expected)
        {
            var text = new LocalizedText("Barber (ru)", english);

            Assert.Equal(expected, text.GetText(CultureInfo.GetCultureInfo(culture)));
        }
    }
}
