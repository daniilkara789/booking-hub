using System;
using System.Threading.Tasks;
using BookingHub.Web.Api;
using BookingHub.Web.Localization;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;

namespace BookingHub.Web.Components
{
    /// <summary>
    /// Base of the components which call the API: shows errors and blocks repeated clicks
    /// </summary>
    public abstract class ApiComponentBase : ComponentBase
    {
        protected string? _error;
        protected bool _isBusy;

        [Inject]
        protected ApiClient Api { get; set; } = null!;

        [Inject]
        protected IStringLocalizer<UiText> Text { get; set; } = null!;

        /// <summary>
        /// Runs the action and keeps its error for the markup
        /// </summary>
        /// <param name="action">Calls of the API</param>
        /// <returns>True when the action has succeeded</returns>
        protected async Task<bool> RunAsync(Func<Task> action)
        {
            _error = null;
            _isBusy = true;
            StateHasChanged();

            try
            {
                await action();

                return true;
            }
            catch (ApiException exception)
            {
                _error = exception.Message;

                return false;
            }
            finally
            {
                _isBusy = false;
                StateHasChanged();
            }
        }
    }
}
