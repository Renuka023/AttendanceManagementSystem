using AttendanceEase.Application.DTOs;
using AttendanceEase.Application.Interfaces;
using AttendanceEase.Domain.Entities;
using AttendanceEase.Domain.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace AttendanceEase.Application.Services
{
    public class LoginService : ILoginService
    {
        private readonly IUserRepository userRepository;
        private readonly IConfiguration configuration;

        public LoginService(
            IUserRepository userRepository,
            IConfiguration configuration)
        {
            this.userRepository = userRepository;
            this.configuration = configuration;
        }

        public LoginResponseDto Login(LoginRequestDto dto)
        
            {
                var user = userRepository.GetUserByUserName(dto.UserName);

                if (user == null)
                    return null;

                var passwordHasher = new PasswordHasher<User>();

                var result = passwordHasher.VerifyHashedPassword(
                    user,
                    user.PasswordHash,
                    dto.Password
                );

                if (result == PasswordVerificationResult.Failed)
                    return null;

                if (user.Role == null)
                    return null;

                var jwtSettings = configuration.GetSection("JwtSettings");

                var secretKey = jwtSettings["Key"];
                var issuer = jwtSettings["Issuer"];
                var audience = jwtSettings["Audience"];

                var key = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(secretKey)
                );

                var credentials = new SigningCredentials(
                    key,
                    SecurityAlgorithms.HmacSha256
                );

                var claims = new[]
                {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.Role, user.Role.RoleName)
            };

                var token = new JwtSecurityToken(
                    issuer: issuer,
                    audience: audience,
                    claims: claims,
                    expires: DateTime.UtcNow.AddHours(1),
                    signingCredentials: credentials
                );

                return new LoginResponseDto
                {
                    Id = user.Id,
                    UserName = user.UserName,
                    RoleName = user.Role.RoleName,
                    Token = new JwtSecurityTokenHandler()
                        .WriteToken(token)
                };
            }
        }
    }
    

