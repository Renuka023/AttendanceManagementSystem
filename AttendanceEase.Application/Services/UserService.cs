using AttendanceEase.Application.DTOs;
using AttendanceEase.Application.Interfaces;
using AttendanceEase.Domain.Entities;
using AttendanceEase.Domain.Interfaces;
using AutoMapper;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Text;

namespace AttendanceEase.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository userRepository;
        private readonly IMapper mapper;
        private readonly IPasswordHasher<User> passwordHasher;

        public UserService(IUserRepository userRepository, IMapper mapper, IPasswordHasher<User> passwordHasher)
        {
            this.userRepository = userRepository;
            this.mapper = mapper;
            this.passwordHasher = passwordHasher;
        }

        public int AddUser(UserDto userDto)
        {
            var user = mapper.Map<User>(userDto);

            user.PasswordHash = passwordHasher.HashPassword(
                user,
                userDto.Password
            );

            user.CreatedAt = DateTime.Now;

            var userId = userRepository.AddUser(user);

            return userId;
        }

        public bool DeleteUser(int id)
        {
            var result = userRepository.DeleteUser(id);
            return result;
        }

        public List<UserDto> GetAllUsers()
        {
            var userList = userRepository.GetAllUsers();

            foreach (var user in userList)
            {
                Console.WriteLine(
                    $"User ID: {user.Id}, " +
                    $"Name: {user.UserName}, " +
                    $"Details: {user.UserDetails?.FullName ?? "NULL"}"
                );
            }

            var userDtoList = mapper.Map<List<UserDto>>(userList);

            return userDtoList;
        }

        public UserDto GetUserById(int id)
        {
            var user = userRepository.GetUserById(id);
            var userDto = mapper.Map<UserDto>(user);
            return userDto;
        }

        public UserDto UpdateUser(UserDto userDto)
        {
            var user = mapper.Map<User>(userDto);

            var updatedUser = userRepository.UpdateUser(user);

            return mapper.Map<UserDto>(updatedUser);
        }
    }
}