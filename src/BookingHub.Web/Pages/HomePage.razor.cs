using System.Threading.Tasks;
using BookingHub.Domain.Enums;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

namespace BookingHub.Web.Pages
{
    /// <summary>
    /// Opens the start page of the role after the sign-in
    /// </summary>
    public partial class HomePage : ComponentBase
    {
        [Inject]
        private NavigationManager Navigation { get; set; } = null!;

        [CascadingParameter]
        private Task<AuthenticationState> AuthenticationState { get; set; } = null!;

        protected override async Task OnInitializedAsync()
        {
            AuthenticationState state = await AuthenticationState;
            bool isAdministrator = state.User.IsInRole(nameof(UserRole.Administrator));
            Navigation.NavigateTo(isAdministrator ? "admin/bookings" : "book", replace: true);
        }
    }
}
