using ExpenseTrackerApi.DTOs;

namespace ExpenseTrackerApi.Services
{
    public interface IUserAuthenticationService
    {
        Task RegisterAsync(RegisterDto dto);

        Task<LoginResponseDto?> LoginAsync(LoginDto dto);

    }
}
