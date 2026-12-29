using System.Threading.Tasks;
using BookingHub.Contracts.Localization;
using Microsoft.AspNetCore.Components;

namespace BookingHub.Web.Layout
{
    public partial class MainLayout : LayoutComponentBase
    {
        private async Task SignOutAsync()
        {
            await Session.SignOutAsync();
            Navigation.NavigateTo(string.Empty);
        }

        private Task ChangeLanguageAsync()
        {
            bool isEnglish = Language.Current == SupportedLanguages.ENGLISH;

            return Language.ChangeAsync(isEnglish ? SupportedLanguages.RUSSIAN : SupportedLanguages.ENGLISH);
        }
    }
}
