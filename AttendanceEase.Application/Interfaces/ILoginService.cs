using AttendanceEase.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace AttendanceEase.Application.Interfaces
{
    public interface ILoginService
    {
        LoginResponseDto Login(LoginRequestDto dto);
    }
}
