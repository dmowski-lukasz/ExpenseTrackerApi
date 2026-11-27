using ExpenseTrackerApi.DTOs;

namespace ExpenseTrackerApi.Services
{
    public interface IUserAuthenticationService
    {
        Task RegisterAsync(RegisterDto dto);

        //Task<bool> LoginAsync(LoginDto dto);

        Task<LoginResponseDto?> LoginAsync(LoginDto dto);

    }
}
