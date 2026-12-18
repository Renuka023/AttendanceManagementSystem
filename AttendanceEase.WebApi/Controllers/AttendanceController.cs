using AttendanceEase.Application.DTOs;
using AttendanceEase.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceEase.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttendanceController : ControllerBase
    {
        private readonly IAttendanceService attendanceService;

        public AttendanceController(IAttendanceService attendanceService)
        {
            this.attendanceService = attendanceService;
        }
        [HttpGet]
        public IActionResult GetAllAttendances()
        {
            var result = new List<AttendanceDto>();
            try
            {
                var attendances = attendanceService.GetAllAttendances();
                if (attendances == null || attendances.Count == 0)
                {
                    return NotFound("No attendances found.");
                }

                result =attendances;
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
            return Ok(result);

        }
        [HttpGet("{id}")]
        public IActionResult GetAttendanceById(int id)
        {
            var result = new AttendanceDto();
            try
            {
                var attendance = attendanceService.GetAttendanceById(id);
                if (attendance == null)
                {
                    return NotFound("Attendance not found.");
                }

                result=attendance;
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
            return Ok(result);
        }
        [HttpPost]
        public IActionResult AddAttendance([FromBody] AttendanceDto attendanceDto)
        {
            try
            {
              var attendanceId=  attendanceService.AddAttendance(attendanceDto);
                return Ok(attendanceId);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        [HttpPut]
        public IActionResult UpdateAttendance([FromBody] AttendanceDto attendanceDto)
        {
            try
            {
                var updatedAttendance = attendanceService.UpdateAttendance(attendanceDto);
                return Ok(updatedAttendance);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    Message = ex.Message,
                    RootCause = ex.GetBaseException().Message,
                    InnerException = ex.InnerException?.Message
                });
            }
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteAttendance(int id)
        {
            try
            {
                var deleted = attendanceService.DeleteAttendance(id);
                if (!deleted)
                {
                    return NotFound("Attendance not found.");
                }
                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
