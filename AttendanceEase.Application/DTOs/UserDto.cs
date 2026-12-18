using System;
using System.Collections.Generic;
using System.Text;

namespace AttendanceEase.Application.DTOs
{
    public class UserDto
    {
        public int Id { get; set; }

        public string UserName { get; set; }

        public string? Password { get; set; }

        public string? Email { get; set; }

        public int RoleID { get; set; }
        public string? RoleName { get; set; }

        public DateTime CreatedAt { get; set; }
        //public RoleDto? Role { get; set; }
        public UserDetailsDto? UserDetails { get; set; }
        public ICollection<AttendanceDto>? Attendances { get; set; }
    }
}
