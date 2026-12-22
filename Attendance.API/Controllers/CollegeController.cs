using Attendance.Application.DTOs;
using Attendance.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;

using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Attendance.API.Controllers
{
    [Route("api")]
    [ApiController]
    public class CollegeController : ControllerBase
    {
        private readonly IAuthService auth;
        private readonly IUserService users;
        private readonly IAttendanceService attendance;

        public CollegeController(IAuthService auth, IUserService users, IAttendanceService attendance)
        {
            this.auth = auth;
            this.users = users;
            this.attendance = attendance;
        }

        // Who is logged in? These values come from the token.
        private int CurrentUserId
        {
            get { return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)); }
        }

        private string CurrentRole
        {
            get { return User.FindFirstValue(ClaimTypes.Role); }
        }

        private string CurrentName
        {
            get { return User.FindFirstValue(ClaimTypes.Name); }
        }

        // ---------------- Setup and Login ----------------

        [AllowAnonymous]
        [HttpPost("setup")]
        public IActionResult Setup(SaveUserDto dto)
        {
            try
            {
                this.auth.Setup(dto);
                return Ok(new { message = "Admin created. Now login." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public IActionResult Login(LoginDto dto)
        {
            try
            {
                return Ok(auth.Login(dto));
            }
            catch (Exception ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }

        // ---------------- Roles ----------------

        [Authorize(Roles = "Admin,Faculty")]
        [HttpGet("roles")]
        public IActionResult GetRoles()
        {
            return Ok(users.GetRoles());
        }

        // ---------------- Users ----------------

        [Authorize(Roles = "Admin,Faculty")]
        [HttpGet("users")]
        public IActionResult GetUsers()
        {
            return Ok(users.GetAll(CurrentRole));
        }

        [Authorize]
        [HttpGet("users/{id}")]
        public IActionResult GetUser(int id)
        {
            try
            {
                return Ok(users.GetById(id, CurrentUserId, CurrentRole));
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [Authorize(Roles = "Admin,Faculty")]
        [HttpPost("users")]
        public IActionResult AddUser(SaveUserDto dto)
        {
            try
            {
                users.Add(dto, CurrentRole);
                return Ok(new { message = "User added" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("users/{id}")]
        public IActionResult UpdateUser(int id, SaveUserDto dto)
        {
            try
            {
                users.Update(id, dto);
                return Ok(new { message = "User updated" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("users/{id}")]
        public IActionResult DeleteUser(int id)
        {
            try
            {
                users.Delete(id, CurrentUserId);
                return Ok(new { message = "User deleted" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // ---------------- Attendance ----------------

        [Authorize]
        [HttpGet("attendance")]
        public IActionResult GetAttendance()
        {
            return Ok(attendance.GetAll(CurrentUserId, CurrentRole));
        }

        [Authorize(Roles = "Admin,Faculty")]
        [HttpPost("attendance")]
        public IActionResult AddAttendance(SaveAttendanceDto dto)
        {
            try
            {
                attendance.Add(dto, CurrentName);
                return Ok(new { message = "Attendance added" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [Authorize(Roles = "Admin,Faculty")]
        [HttpPut("attendance/{id}")]
        public IActionResult UpdateAttendance(int id, SaveAttendanceDto dto)
        {
            try
            {
                attendance.Update(id, dto, CurrentName, CurrentRole);
                return Ok(new { message = "Attendance updated" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("attendance/{id}")]
        public IActionResult DeleteAttendance(int id)
        {
            try
            {
                attendance.Delete(id);
                return Ok(new { message = "Attendance deleted" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
