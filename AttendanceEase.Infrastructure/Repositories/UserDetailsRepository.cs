using AttendanceEase.Domain.Entities;
using AttendanceEase.Domain.Interfaces;
using AttendanceEase.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace AttendanceEase.Infrastructure.Repositories
{
    public class UserDetailsRepository : IUserDetailsRepository
    {
        private readonly AppDbContext dbContext;

        public UserDetailsRepository(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public int AddUserDetails(UserDetails userDetails)
        {
            dbContext.UserDetails.Add(userDetails);
            dbContext.SaveChanges();
            return userDetails.UserID;
        }

        public bool DeleteUserDetails(int id)
        {
            var userDetails = dbContext.UserDetails.FirstOrDefault(u => u.UserID == id);
            if (userDetails == null) return false;

            dbContext.UserDetails.Remove(userDetails);
            dbContext.SaveChanges();
            return true;
        }
        
        public List<UserDetails> GetAllUserDetails()
        {
            return dbContext.UserDetails.ToList();
        }

        public UserDetails GetUserDetailsById(int id)
        {
            return dbContext.UserDetails.FirstOrDefault(u => u.UserID == id);
        }
        

        public UserDetails UpdateUserDetails(UserDetails userDetails)
        {
           dbContext.UserDetails.Update(userDetails);
            dbContext.SaveChanges();
            return userDetails;
        }
    }
}
