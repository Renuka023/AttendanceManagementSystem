using AttendanceEase.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace AttendanceEase.Application.Interfaces
{
    public interface IRoleService
    {
        List<RoleDto> GetAllRoles();
        RoleDto GetRoleById(int id);
        int AddRole(RoleDto roleDto);
        RoleDto UpdateRole(RoleDto roleDto);
        bool DeleteRole(int id);
    }
}
