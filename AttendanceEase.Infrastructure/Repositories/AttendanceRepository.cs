using AttendanceEase.Domain.Entities;
using AttendanceEase.Domain.Interfaces;
using AttendanceEase.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace AttendanceEase.Infrastructure.Repositories
{
    public class AttendanceRepository : IAttendanceRepository
    {
        private readonly AppDbContext dbContext;

        public AttendanceRepository(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public int AddAttendance(Attendance attendance)
        {
            dbContext.Attendances.Add(attendance);
            dbContext.SaveChanges();
            return attendance.AttendanceID;
        }

        public bool DeleteAttendance(int id)
        {
            var attendance = GetAttendanceById(id);
            if (attendance == null)
            {
                return false;

            }

            dbContext.Attendances.Remove(attendance);
            dbContext.SaveChanges();
            return true;
        }

        public List<Attendance> GetAllAttendances()
        {
            return dbContext.Attendances.ToList();
        }

        public Attendance GetAttendanceById(int id)
        {
            return dbContext.Attendances.FirstOrDefault(a => a.AttendanceID == id);
        }

        public Attendance UpdateAttendance(Attendance attendance)
        {
            try
            {
                var existingAttendance = dbContext.Attendances
                    .FirstOrDefault(a => a.AttendanceID == attendance.AttendanceID);

                if (existingAttendance == null)
                {
                    throw new Exception("Attendance record not found.");
                }

                // Update existing attendance fields
                existingAttendance.UserID = attendance.UserID;
                existingAttendance.Date = attendance.Date;
                existingAttendance.Status = attendance.Status;
                existingAttendance.Course = attendance.Course;
                existingAttendance.RecordedBy = attendance.RecordedBy;

                dbContext.SaveChanges();

                return existingAttendance;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.GetBaseException().Message);
            }
        }
    }
}

