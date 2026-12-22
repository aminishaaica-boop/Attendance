using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Attendance.Application.DTOs;
using Attendance.Application.Interfaces;
using Attendance.Domain.Entities;
using Attendance.Domain.Interfaces;
using AutoMapper;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Attendance.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository users;
    private readonly IRoleRepository roles;
    private readonly IMapper mapper;
    private readonly IConfiguration config;

    public AuthService(IUserRepository users, IRoleRepository roles, IMapper mapper, IConfiguration config)
    {
        this.users = users;
        this.roles = roles;
        this.mapper = mapper;
        this.config = config;
    }

    public LoginResponseDto Login(LoginDto dto)
    {
        var user = users.GetByUserName(dto.UserName);

        // same message for both mistakes, so nobody can guess which user names exist
        if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            throw new Exception("Invalid user name or password");

        var response = new LoginResponseDto();
        response.Token = CreateToken(user);
        response.UserId = user.Id;
        response.UserName = user.UserName;
        response.FullName = user.UserDetails.FullName;
        response.Role = user.Role.RoleName;
        return response;
    }

    // Run once: creates the 3 roles and the first Admin
    public void Setup(SaveUserDto dto)
    {
        if (users.AnyUsers())
            throw new Exception("Setup is already done");

        if (!roles.Any())
        {
            roles.Add(new Role { RoleName = "Admin", Description = "System administrator" });
            roles.Add(new Role { RoleName = "Faculty", Description = "Teaching staff" });
            roles.Add(new Role { RoleName = "Student", Description = "Enrolled student" });
        }

        var adminRole = roles.GetByName("Admin");

        var user = new User();
        user.UserName = dto.UserName;
        user.Email = dto.Email;
        user.RoleId = adminRole.RoleId;
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
        user.CreatedAt = DateTime.Now;
        user.UserDetails = mapper.Map<UserDetails>(dto);

        users.Add(user);
    }

    // The token is the "entry pass": it holds the user id, name and role
    private string CreateToken(User user)
    {
        var claims = new List<Claim>();
        claims.Add(new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()));
        claims.Add(new Claim(ClaimTypes.Name, user.UserDetails.FullName));
        claims.Add(new Claim(ClaimTypes.Role, user.Role.RoleName));

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: config["Jwt:Issuer"],
            audience: config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.Now.AddHours(8),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}