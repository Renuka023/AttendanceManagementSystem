using AttendanceEase.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AttendanceEase.Domain.Interfaces
{
    public interface IUserDetailsRepository
    {
        List<UserDetails> GetAllUserDetails();
        UserDetails GetUserDetailsById(int id);
        int AddUserDetails(UserDetails userDetails);
        UserDetails UpdateUserDetails(UserDetails userDetails);
        bool DeleteUserDetails(int id);
    }
}
