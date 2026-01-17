using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ShortUrl.Application.DTOs.Auth;
using ShortUrl.Application.Interfaces;
using ShortUrl.Domain.Entities;
using ShortUrl.Domain.Enums;
using ShortUrl.Domain.Interfaces;

namespace ShortUrl.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _uow;
        private readonly IJwtTokenGenerator _jwt;
        private readonly IPasswordHasher _passwordHasher;

        public AuthService(
            IUnitOfWork uow,
            IJwtTokenGenerator jwt,
            IPasswordHasher passwordHasher)
        {
            _uow = uow;
            _jwt = jwt;
            _passwordHasher = passwordHasher;
        }

        public async Task<AuthResultDto> LoginAsync(LoginRequestDto dto)
        {
            var user = await _uow.Users.GetByUserNameAsync(dto.Name)
                ?? throw new UnauthorizedAccessException();

            if (!_passwordHasher.Verify(user.PasswordHash, dto.Password))
                throw new UnauthorizedAccessException();

            var token = _jwt.GenerateToken(
                user.Id,
                user.Name,
                user.Role.ToString());

            return new AuthResultDto
            {
                Token = token,
                Name = user.Name,
                Role = user.Role.ToString()
            };
        }

        public async Task RegisterAsync(RegisterRequestDto dto)
        {
            var exists = await _uow.Users.GetByUserNameAsync(dto.Name);
            if (exists != null)
                throw new InvalidOperationException("User already exists");

            var user = new User
            {
                Name = dto.Name,
                PasswordHash = _passwordHasher.Hash(dto.Password),
                Role = UserRole.User
            };

            await _uow.Users.AddAsync(user);
            await _uow.SaveChangesAsync();
        }
    }
}
