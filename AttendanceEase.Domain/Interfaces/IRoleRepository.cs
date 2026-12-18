using AttendanceEase.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AttendanceEase.Domain.Interfaces
{
    public interface IRoleRepository
    {
        List<Role> GetAllRoles();
        Role GetRoleById(int id);
        int AddRole(Role role);
        Role UpdateRole(Role role);
        bool DeleteRole(int id);
    }
}
