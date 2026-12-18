using AttendanceEase.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace AttendanceEase.Application.Interfaces
{
    public interface IUserDetailsService
    {
        List<UserDetailsDto> GetAllUserDetails();
        UserDetailsDto GetUserDetailsById(int id);
        int AddUserDetails(UserDetailsDto userDetailsDto);
        UserDetailsDto UpdateUserDetails(UserDetailsDto userDetailsDto);
        bool DeleteUserDetails(int id);
    }
}
