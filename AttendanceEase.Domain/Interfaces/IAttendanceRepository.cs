using AttendanceEase.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace AttendanceEase.Domain.Interfaces
{
    public interface IAttendanceRepository
    {
        List<Attendance> GetAllAttendances();
        Attendance GetAttendanceById(int id);
        int AddAttendance(Attendance attendance);
        Attendance UpdateAttendance(Attendance attendance);
        bool DeleteAttendance(int id);
    }
}
