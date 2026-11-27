using ExpenseTrackerApi.Data;
using ExpenseTrackerApi.DTOs;
using ExpenseTrackerApi.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Configuration;

namespace ExpenseTrackerApi.Services
{
    public class UserAuthenticationService : IUserAuthenticationService
    {
        private readonly ApplicationDbContext _dbContext;

        private readonly IConfiguration _configuration;

        public UserAuthenticationService(ApplicationDbContext dbContext, IConfiguration configuration)
        {
            _dbContext = dbContext;
            _configuration = configuration;
        }

        public async Task RegisterAsync(RegisterDto dto)
        {

            var user = new User
            {
                Email = dto.Email,

                // tymczasowo
                //PasswordHash = dto.Password
            };

            var passwordHasher = new PasswordHasher<User>();

            user.PasswordHash = passwordHasher
                .HashPassword(user, dto.Password);

            _dbContext.Users.Add(user);

            await _dbContext.SaveChangesAsync();
        }

        public async Task<LoginResponseDto?> LoginAsync(LoginDto dto)
        {
            var user = await _dbContext.Users
                .FirstOrDefaultAsync(x => x.Email == dto.Email);

            if (user is null)
            {
                return null;
            }

            //return user.PasswordHash == dto.Password;

            var passwordHasher = new PasswordHasher<User>();

            //var result = passwordHasher.VerifyHashedPassword(
            //    user,
            //    user.PasswordHash,
            //    dto.Password);

            //return result == PasswordVerificationResult.Success;

            var verificationResult =
        passwordHasher.VerifyHashedPassword(
            user,
            user.PasswordHash,
            dto.Password);

            if (verificationResult != PasswordVerificationResult.Success)
            {
                return null;
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email)
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    _configuration["Jwt:Key"]!));

            var credentials = new SigningCredentials(
                key,
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(1),
                signingCredentials: credentials);

            var jwtToken =
                new JwtSecurityTokenHandler()
                    .WriteToken(token);

            return new LoginResponseDto
            {
                Token = jwtToken
            };
        }
    }
}
