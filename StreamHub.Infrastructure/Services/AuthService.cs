using Microsoft.EntityFrameworkCore;
using StreamHub.Application.Common.Interfaces;
using StreamHub.Application.DTOs.Auth;
using StreamHub.Domain.Entities;
using StreamHub.Domain.Exceptions;
using StreamHub.Infrastructure.Data;
using System.Threading.Tasks;

namespace StreamHub.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IJwtService _jwtService;
        private readonly IEmailService _emailService;

        public AuthService(IUnitOfWork unitOfWork, IJwtService jwtService, IEmailService emailService)
        {
            _unitOfWork = unitOfWork;
            _jwtService = jwtService;
            _emailService = emailService;
        }

        public async Task<AuthResponseDto> RegisterAsync(RegisterDto registerDto)
        {
            var userRepo = _unitOfWork.Repository<User>();

            if ((await userRepo.FindAsync(u => u.Email == registerDto.Email)).Any())
            {
                throw new BadRequestException("Email is already taken.");
            }

            if ((await userRepo.FindAsync(u => u.Username == registerDto.Username)).Any())
            {
                throw new BadRequestException("Username is already taken.");
            }

            var confirmationToken = Guid.NewGuid().ToString().Substring(0, 6).ToUpper();

            var user = new User
            {
                Username = registerDto.Username,
                Email = registerDto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password),
                ConfirmationToken = confirmationToken,
                TokenExpiry = DateTime.UtcNow.AddHours(24)
            };

            await userRepo.AddAsync(user);
            await _unitOfWork.SaveChangesAsync();

            await _emailService.SendEmailAsync(user.Email, "Confirm your email", $"Your confirmation code is: {confirmationToken}");

            var token = _jwtService.GenerateToken(user);

            return new AuthResponseDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                Token = token
            };
        }

        public async Task ConfirmEmailAsync(string email, string token)
        {
            var userRepo = _unitOfWork.Repository<User>();
            var user = (await userRepo.FindAsync(u => u.Email == email)).FirstOrDefault();

            if (user == null || user.ConfirmationToken != token || user.TokenExpiry < DateTime.UtcNow)
            {
                throw new BadRequestException("Invalid or expired confirmation token.");
            }

            user.EmailConfirmed = true;
            user.ConfirmationToken = null;
            user.TokenExpiry = null;

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<AuthResponseDto> LoginAsync(LoginDto loginDto)
        {
            var userRepo = _unitOfWork.Repository<User>();
            var user = (await userRepo.FindAsync(u => u.Email == loginDto.Email)).FirstOrDefault();

            if (user == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash))
            {
                throw new BadRequestException("Invalid email or password.");
            }

            var token = _jwtService.GenerateToken(user);

            return new AuthResponseDto
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                Token = token
            };
        }
    }
}
