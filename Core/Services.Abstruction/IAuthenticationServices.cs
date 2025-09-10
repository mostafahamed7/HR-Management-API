using Shared.DTOs;

namespace Services.Abstruction
{
    public interface IAuthenticationServices
    {
        public Task<UserResultDto> RegisterAsync(RegisterDto registerDto); 
        public Task<UserResultDto> LoginAsync(LoginDto loginDto); 
        public Task<bool> CheckEmailExists(string email);
    }
}
