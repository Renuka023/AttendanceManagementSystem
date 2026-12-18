using AttendanceEase.Domain.Entities;
using AttendanceEase.Domain.Interfaces;
using AttendanceEase.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace AttendanceEase.Infrastructure.Repositories
{
    public class RoleRepository : IRoleRepository
    {
        private readonly AppDbContext dbContext;

        public RoleRepository(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public int AddRole(Role role)
        {
            dbContext.Roles.Add(role);
            dbContext.SaveChanges();
            return role.RoleID;
        }

        public bool DeleteRole(int id)
        {
            var role = dbContext.Roles.FirstOrDefault(r => r.RoleID == id);
            if (role == null) return false;

            dbContext.Roles.Remove(role);
            dbContext.SaveChanges();
            return true;
        }

        public List<Role> GetAllRoles()
        {
            return dbContext.Roles.ToList();
        }

        public Role GetRoleById(int id)
        {
            return dbContext.Roles.FirstOrDefault(r => r.RoleID == id);
        }

        public Role UpdateRole(Role role)
        {
            dbContext.Roles.Update(role);

            dbContext.SaveChanges();
            return role;
        }
    }
}
