using AttendanceEase.Domain.Entities;
using AttendanceEase.Domain.Interfaces;
using AttendanceEase.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace AttendanceEase.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext dbContext;

        public UserRepository(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public int AddUser(User user)
        {
            try
            {
                dbContext.Users.Add(user);
                dbContext.SaveChanges();

                return user.Id;
            }
            catch (Exception ex)
            {
                throw new Exception(
                    ex.InnerException?.Message ?? ex.Message
                );
            }
        }

        public bool DeleteUser(int id)
        {
            var user = dbContext.Users.FirstOrDefault(u => u.Id == id);
            if (user == null) return false;

            dbContext.Users.Remove(user);
            dbContext.SaveChanges();
            return true;
        }
        

        public List<User> GetAllUsers()
        {
            return dbContext.Users
       .Include(u => u.UserDetails)
       .Include(u => u.Role)
       .ToList();
        }

        public User GetUserById(int id)
        {
            return dbContext.Users
        .Include(u => u.UserDetails)
        .Include(u => u.Role)
        .FirstOrDefault(u => u.Id == id);
        }

        public User GetUserByUserName(string userName)
        {
            return dbContext.Users
        .Include(u => u.Role)
        .FirstOrDefault(u => u.UserName == userName);
        }

        public User UpdateUser(User user)
        {
            try
            {
                var existingUser = dbContext.Users
                    .Include(u => u.UserDetails)
                    .FirstOrDefault(u => u.Id == user.Id);

                if (existingUser == null)
                {
                    throw new Exception("User not found.");
                }

                // Update User fields
                existingUser.UserName = user.UserName;
                existingUser.Email = user.Email;
                existingUser.RoleID = user.RoleID;

                // Update UserDetails fields
                if (user.UserDetails != null)
                {
                    if (existingUser.UserDetails == null)
                    {
                        user.UserDetails.UserID = existingUser.Id;
                        existingUser.UserDetails = user.UserDetails;
                    }
                    else
                    {
                        existingUser.UserDetails.FullName = user.UserDetails.FullName;
                        existingUser.UserDetails.DOB = user.UserDetails.DOB;
                        existingUser.UserDetails.Gender = user.UserDetails.Gender;
                        existingUser.UserDetails.PhoneNumber = user.UserDetails.PhoneNumber;
                        existingUser.UserDetails.Address = user.UserDetails.Address;
                        existingUser.UserDetails.Department = user.UserDetails.Department;
                        existingUser.UserDetails.Year = user.UserDetails.Year;
                    }
                }

                dbContext.SaveChanges();

                return existingUser;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.GetBaseException().Message);
            }
        }
    }
}
