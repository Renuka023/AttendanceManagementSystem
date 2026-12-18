using AttendanceEase.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AttendanceEase.Domain.Interfaces
{
    public interface IUserRepository
    {
        List<User> GetAllUsers();
        User GetUserById(int id);
        int AddUser(User user);
        User UpdateUser(User user);
        bool DeleteUser(int id);
        User GetUserByUserName(string userName);
    }
}
