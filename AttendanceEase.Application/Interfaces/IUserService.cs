using AttendanceEase.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace AttendanceEase.Application.Interfaces
{
    public interface IUserService
    {
        List<UserDto> GetAllUsers();
        UserDto GetUserById(int id);
        int AddUser(UserDto userDto);
        UserDto UpdateUser(UserDto userDto);
        bool DeleteUser(int id);

    }
}
