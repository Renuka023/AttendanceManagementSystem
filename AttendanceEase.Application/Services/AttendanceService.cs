using AttendanceEase.Application.DTOs;
using AttendanceEase.Application.Interfaces;
using AttendanceEase.Domain.Entities;
using AttendanceEase.Domain.Interfaces;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace AttendanceEase.Application.Services
{
    public class AttendanceService : IAttendanceService
    {
        private readonly IAttendanceRepository attendanceRepository;
        private readonly IMapper mapper;

        public AttendanceService(IAttendanceRepository attendanceRepository,IMapper mapper)
        {
            this.attendanceRepository = attendanceRepository;
            this.mapper = mapper;
        }
        public int AddAttendance(AttendanceDto attendanceDto)
        {
           var attendance = mapper.Map<Attendance>(attendanceDto);
            var attendanceId = attendanceRepository.AddAttendance(attendance);
            return attendanceId;
        }

        public bool DeleteAttendance(int id)
        {
            var result = attendanceRepository.DeleteAttendance(id);
            return result;
        }

        public List<AttendanceDto> GetAllAttendances()
        {
            var attendances = attendanceRepository.GetAllAttendances();
            var attendanceDtos = mapper.Map<List<AttendanceDto>>(attendances);
            return attendanceDtos;
        }

        public AttendanceDto GetAttendanceById(int id)
        {
            var attendance = attendanceRepository.GetAttendanceById(id);
            var attendanceDto = mapper.Map<AttendanceDto>(attendance);
            return attendanceDto;
        }

        public AttendanceDto UpdateAttendance(AttendanceDto attendanceDto)
        {
            var attendance = mapper.Map<Attendance>(attendanceDto);
            var updatedAttendance = attendanceRepository.UpdateAttendance(attendance);
            var updatedAttendanceDto = mapper.Map<AttendanceDto>(updatedAttendance);
            return updatedAttendanceDto;
        }
    }
}
