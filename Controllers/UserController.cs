using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Simple_ClinicBL.DTOs.User;
using Simple_ClinicBL.Services.user;
using System.Security.Claims;

namespace Simple_Clinic.Controllers
{

    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly UserService _userService;

        public UsersController(UserService userService)
        {
            _userService = userService;
        }


        // Create
        [Authorize(Roles = "Admin")] // Only Admins can create new users
        [HttpPost]
        public async Task<IActionResult> Create(CreateUserDTO dto)
        {
            var result = await _userService.CreateUserAsync(dto);
            return Ok(result);
        }

        // Read All
       [AllowAnonymous]
        //[Authorize(Roles = "Admin")] // Only Admins can create new users
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _userService.GetAllUsersAsync();
            return Ok(result);
        }

        // Read By Id
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id, [FromServices] IAuthorizationService authorizationService)
        {
            var result = await _userService.GetUserByIdAsync(id);

            if (result == null)
                return NotFound("User not found");

            // Extract the authenticated user's ID from the JWT.
            // This value was placed into the token during login
            // and validated by the JWT authentication middleware.
            //var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            //// Extract the authenticated user's role from the JWT.
            //// Typical values are "Student" or "Admin".
            //var userRole = User.FindFirstValue(ClaimTypes.Role);

            //// Convert the authenticated user ID from string to integer.
            //// This represents the identity of the caller.
            //int authenticatedStudentId = int.Parse(userId);

            //// Determine whether the current user is an Admin.
            //// Admins are allowed to access any student record.
            //bool isAdmin = userRole == "Admin";

            //// Ownership check:
            //// If the user is NOT an admin and is trying to access
            //// a student record that does not belong to them,
            //// the request is forbidden.
            //if (!isAdmin && authenticatedStudentId != id)
            //    return Forbid(); // Returns HTTP 403 Forbidden


            var authResult = await authorizationService.AuthorizeAsync(
                User,
                id,
                "OwnerOrAdmin");

            if (!authResult.Succeeded)
                return Forbid(); // 403


            // If all checks pass:
            // - The user is authenticated
            // - The student exists
            // - The user is either the owner or an admin
            // Access is granted and the student record is returned.
            return Ok(result);
        }

        // Update
        [Authorize(Roles = "Admin")] // Only Admins can create new users
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UpdateUserDTO dto)
        {
            var result = await _userService.UpdateUserAsync(id, dto);

            if (result == null)
                return NotFound("User not found");

            return Ok(result);
        }

        // Delete
        [Authorize(Roles = "Admin")] // Only Admins can create new users
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _userService.DeleteUserAsync(id);

            if (!result)
                return NotFound("User not found");

            return Ok("User deleted successfully");
        }
    }
}
