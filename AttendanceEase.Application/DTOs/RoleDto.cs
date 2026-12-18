using System;
using System.Collections.Generic;
using System.Text;

namespace AttendanceEase.Application.DTOs
{
    public class RoleDto
    {
        public int RoleID { get; set; }
        public string RoleName { get; set; }
        public string Description { get; set; }
        public ICollection<UserDto>? Users { get; set; }
    }
}
