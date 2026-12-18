using AttendanceEase.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace AttendanceEase.Application.Interfaces
{
    public interface IAttendanceService
    {
        List<AttendanceDto> GetAllAttendances();
        AttendanceDto GetAttendanceById(int id);
        int AddAttendance(AttendanceDto attendanceDto);
        AttendanceDto UpdateAttendance(AttendanceDto attendanceDto);
        bool DeleteAttendance(int id);
    }
}
