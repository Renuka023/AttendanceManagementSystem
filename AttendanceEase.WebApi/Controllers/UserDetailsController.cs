using AttendanceEase.Application.DTOs;
using AttendanceEase.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceEase.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserDetailsController : ControllerBase
    {
        private readonly IUserDetailsService userDetailsService;

        public UserDetailsController(IUserDetailsService userDetailsService)
        {
            this.userDetailsService = userDetailsService;
        }
        [HttpGet]
        public IActionResult GetAllUserDetails()
        {
            var result = new List<UserDetailsDto>();
            try
            {
                var userDetails = userDetailsService.GetAllUserDetails();
                if (userDetails == null || userDetails.Count == 0)
                {
                    return NotFound("No user details found.");
                }
                result = userDetails;
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
                return Ok(result);
        }
        [HttpGet("{id}")]
        public IActionResult GetUserDetailsById(int id)
        {
            var result = new UserDetailsDto();
            try
            {
                var userDetails = userDetailsService.GetUserDetailsById(id);
                if (userDetails == null)
                {
                    return NotFound("User details not found.");
                }
                result = userDetails;
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
            return Ok(result);
        }
        [HttpPost]
        public IActionResult AddUserDetails([FromBody] UserDetailsDto userDetailsDto)
        {
            try
            {
                var userId = userDetailsService.AddUserDetails(userDetailsDto);
                return Ok(userId);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = ex.Message,
                    innerException = ex.InnerException?.Message
                });
            }
        }
        [HttpPut]
        public IActionResult UpdateUserDetails([FromBody] UserDetailsDto userDetailsDto)
        {
            try
            {
                var updatedUserDetails = userDetailsService.UpdateUserDetails(userDetailsDto);
                
                return Ok(updatedUserDetails);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteUserDetails(int id)
        {
            try
            {
                var deleted = userDetailsService.DeleteUserDetails(id);
                if (!deleted)
                {
                    return NotFound("User details not found.");
                }
                return Ok("User details deleted successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }
    }
}
