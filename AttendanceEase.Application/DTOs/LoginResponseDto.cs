using System;
using System.Collections.Generic;
using System.Text;

namespace AttendanceEase.Application.DTOs
{
    public class LoginResponseDto
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string RoleName { get; set; }
        public string Token { get; set; }
    }
}
