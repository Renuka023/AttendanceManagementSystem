using AttendanceEase.Application.DTOs;
using AttendanceEase.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceEase.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService userService;

        public UserController(IUserService userService)
        {
            this.userService = userService;
        }
        [HttpGet]
        public IActionResult GetAllUsers()
        {
            var result = new List<UserDto>();
            try
            {
                var users = userService.GetAllUsers();
                if(users == null || users.Count == 0)
                {
                    return NotFound("No users found.");
                }
                result = users;
              
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error retrieving users: {ex.Message}");
            }
            return Ok(result);
        }
        [HttpGet("{id}")]
        public IActionResult GetUserById(int id)
        {
            var result = new UserDto();
            try
            {
                var user = userService.GetUserById(id);
                if (user == null)
                {
                    return NotFound("User not found.");
                }
                result = user;
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error retrieving user: {ex.Message}");
            }
            return Ok(result);
        }
        [HttpPost]
        public IActionResult AddUser([FromBody] UserDto userDto)
        {
            try
            {
                var userId = userService.AddUser(userDto);

                return Ok(new
                {
                    Message = "User added successfully",
                    UserID = userId
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Message = ex.Message,
                    InnerException = ex.InnerException?.Message
                });
            }
        }

        [HttpPut]
        public IActionResult UpdateUser([FromBody] UserDto userDto)
        {
            try
            {
                var updatedUser = userService.UpdateUser(userDto);
                return Ok(updatedUser);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error updating user: {ex.Message}");
            }
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            try
            {
                var deleted = userService.DeleteUser(id);
                if (!deleted)
                {
                    return NotFound("User not found.");
                }
                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error deleting user: {ex.Message}");
            }
        }
    }
}
