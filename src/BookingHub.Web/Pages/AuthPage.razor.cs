using System.Threading.Tasks;
using BookingHub.Contracts.Auth;
using BookingHub.Web.Auth;
using BookingHub.Web.Components;
using Microsoft.AspNetCore.Components;

namespace BookingHub.Web.Pages
{
    /// <summary>
    /// Sign-in and registration, it is shown instead of any page to a visitor who is not signed in
    /// </summary>
    public partial class AuthPage : ApiComponentBase
    {
        private bool _isRegistration;
        private string _email = string.Empty;
        private string _password = string.Empty;
        private string _fullName = string.Empty;
        private string _phone = string.Empty;

        [Inject]
        private SessionAuthenticationStateProvider Session { get; set; } = null!;

        private void SetRegistration(bool isRegistration)
        {
            _isRegistration = isRegistration;
            _error = null;
        }

        private async Task SubmitAsync()
        {
            AuthResponse? session = null;

            if (await RunAsync(async () => session = _isRegistration ? await RegisterAsync() : await LoginAsync()))
            {
                await Session.SignInAsync(session!);
            }
        }

        private Task<AuthResponse> LoginAsync()
        {
            return Api.LoginAsync(new LoginRequest { Email = _email, Password = _password });
        }

        private Task<AuthResponse> RegisterAsync()
        {
            return Api.RegisterAsync(new RegisterRequest
            {
                Email = _email,
                Password = _password,
                FullName = _fullName.Trim(),
                Phone = string.IsNullOrWhiteSpace(_phone) ? null : _phone.Trim()
            });
        }
    }
}
