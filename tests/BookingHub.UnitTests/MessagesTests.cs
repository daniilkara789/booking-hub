using System;
using System.Globalization;
using BookingHub.Application.Localization;
using BookingHub.Contracts.Localization;
using BookingHub.Domain.Exceptions;
using Xunit;

namespace BookingHub.UnitTests
{
    public sealed class MessagesTests
    {
        [Fact]
        public void EveryErrorHasTextInBothLanguages()
        {
            CultureInfo originalCulture = CultureInfo.CurrentUICulture;
            string[] codes = Enum.GetNames<ErrorCode>();

            try
            {
                for (int i = 0; i < codes.Length; i++)
                {
                    CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(SupportedLanguages.ENGLISH);
                    string? english = Messages.Find(codes[i], 1);
                    CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(SupportedLanguages.RUSSIAN);
                    string? russian = Messages.Find(codes[i], 1);

                    Assert.False(string.IsNullOrEmpty(english), codes[i]);
                    Assert.False(string.IsNullOrEmpty(russian), codes[i]);
                    Assert.NotEqual(english, russian);
                }
            }
            finally
            {
                CultureInfo.CurrentUICulture = originalCulture;
            }
        }
    }
}
