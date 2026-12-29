using System.Globalization;
using System.Threading.Tasks;
using BookingHub.Contracts.Localization;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace BookingHub.Web.Localization
{
    /// <summary>
    /// Keeps the language of the interface in the browser
    /// </summary>
    public sealed class LanguageService
    {
        private const string STORAGE_KEY = "bookinghub.language";

        private readonly IJSRuntime _jsRuntime;
        private readonly NavigationManager _navigationManager;

        public string Current { get { return CultureInfo.CurrentUICulture.TwoLetterISOLanguageName; } }

        public LanguageService(IJSRuntime jsRuntime, NavigationManager navigationManager)
        {
            _jsRuntime = jsRuntime;
            _navigationManager = navigationManager;
        }

        /// <summary>
        /// Returns the chosen language, or the language of the browser when nothing has been chosen
        /// </summary>
        public async Task<CultureInfo> LoadAsync()
        {
            string? stored = await _jsRuntime.InvokeAsync<string?>("localStorage.getItem", STORAGE_KEY);
            string language = Normalize(stored ?? CultureInfo.CurrentCulture.TwoLetterISOLanguageName);
            await _jsRuntime.InvokeVoidAsync("document.documentElement.setAttribute", "lang", language);

            return CultureInfo.GetCultureInfo(language);
        }

        public async Task ChangeAsync(string language)
        {
            await _jsRuntime.InvokeVoidAsync("localStorage.setItem", STORAGE_KEY, Normalize(language));
            _navigationManager.Refresh(forceReload: true);
        }

        private static string Normalize(string language)
        {
            return language == SupportedLanguages.ENGLISH ? SupportedLanguages.ENGLISH : SupportedLanguages.DEFAULT;
        }
    }
}
