using Domain.Entities.Identity;
using Domain.Exceptions;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Services.Abstruction;
using Shared;
using Shared.DTOs;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Services
{
    public class AuthenticationServices(
        UserManager<User> userManager,
        IOptions<JwtOptions> options
        ) : IAuthenticationServices
    {
        public async Task<UserResultDto> RegisterAsync(RegisterDto registerDto)
        {
            var user = new User
            {
                DisplayName = registerDto.EmployeeName,
                UserName = registerDto.UserName,
                Email = registerDto.Email
            };
            var result = await userManager.CreateAsync(user, registerDto.Password);
            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => e.Description).ToList();
                throw new ValidationException(errors);
            }
            // Generate Token & Response
            return new UserResultDto(
                user.DisplayName,
                user.Email,
                await CreateTokenAsync(user)
                );
        }

        public async Task<UserResultDto> LoginAsync(LoginDto loginDto)
        {
            // Check on Emil & Password
            // 1. Check If there is user under this Email
            var user = await userManager.FindByEmailAsync(loginDto.Email);
            if (user == null)
                throw new UnAuthorizedException($"Email {loginDto.Email} does not exist");

            // 2. Check If Password is correct
            var result = await userManager.CheckPasswordAsync(user, loginDto.Password);
            if (!result)
                throw new UnAuthorizedException();

            // Generate Token & Response
            return new UserResultDto(
                user.DisplayName,
                user.Email,
                await CreateTokenAsync(user)
                );
        }


        public async Task<bool> CheckEmailExists(string email)
        {
            var user = await userManager.FindByEmailAsync(email);
            return user != null;
        }


        private async Task<string> CreateTokenAsync(User user)
        {
            var JwtOptions = options.Value;
            // Create Claims
            var authClaims = new List<Claim>
            {
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.NameIdentifier, user.Id)
            };
            // Add Roles To Claims
            var roles = await userManager.GetRolesAsync(user);
            foreach (var role in roles)
            {
                authClaims.Add(new Claim(ClaimTypes.Role, role));
            }
            // Create Secret Key
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtOptions.SecretKey));

            // Create Algorithm
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // Create Token
            var token = new JwtSecurityToken(
                issuer: JwtOptions.Issuer,
                audience: JwtOptions.Audience,
                claims: authClaims,
                expires: DateTime.Now.AddDays(JwtOptions.DiurationInDays),
                signingCredentials: creds
            );
            // Create Object from JwtSecurityTokenHandler
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
