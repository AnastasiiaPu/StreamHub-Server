using StreamHub.Application.DTOs.Auth;
using System.Threading.Tasks;

namespace StreamHub.Application.Common.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto);
        Task<AuthResponseDto> LoginAsync(LoginDto loginDto);
        Task ConfirmEmailAsync(string email, string token);
    }
}
