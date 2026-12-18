using AttendanceEase.Application.DTOs;
using AttendanceEase.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceEase.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleController : ControllerBase
    {
        private readonly IRoleService roleService;

        public RoleController(IRoleService roleService)
        {
            this.roleService = roleService;
        }
        [HttpGet]
        public IActionResult GetAllRoles()
        {
           var result = new List<RoleDto>();
            try
            {
              var  roles = roleService.GetAllRoles();
                if(roles == null || roles.Count == 0)
                {
                    return NotFound("No roles found.");
                }
                result= roles;
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error retrieving roles: {ex.Message}");
            }
            return Ok(result);
        }
        [HttpGet("{id}")]
        public IActionResult GetRoleById(int id)
        {
            var result = new RoleDto();
            try
            {
                var role = roleService.GetRoleById(id);
                if (result == null)
                {
                    return NotFound("Role not found.");
                }
                result = role;
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error retrieving role: {ex.Message}");
            }
            return Ok(result);
        }
        [HttpPost]  
        public IActionResult CreateRole([FromBody] RoleDto roleDto)
        {
            try
            {
                var roleId = roleService.AddRole(roleDto);
                return Ok(roleId);
                
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error creating role: {ex.Message}");
            }
        }
        [HttpPut]
        public IActionResult UpdateRole([FromBody] RoleDto roleDto)
        {
            try
            {
                var updatedRole = roleService.UpdateRole(roleDto);
                return Ok(updatedRole);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error updating role: {ex.Message}");
            }
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteRole(int id)
        {
            try
            {
                var result = roleService.DeleteRole(id);
                if (!result)
                {
                    return NotFound("Role not found.");
                }
                return Ok("Role deleted successfully.");
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Error deleting role: {ex.Message}");
            }
        }
    }
}
