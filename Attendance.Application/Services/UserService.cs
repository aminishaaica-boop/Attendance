using Attendance.Application.DTOs;
using Attendance.Application.Interfaces;
using Attendance.Domain.Entities;
using Attendance.Domain.Interfaces;
using AutoMapper;

namespace Attendance.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository users;
    private readonly IRoleRepository roles;
    private readonly IMapper mapper;

    public UserService(IUserRepository users, IRoleRepository roles, IMapper mapper)
    {
        this.users = users;
        this.roles = roles;
        this.mapper = mapper;
    }

    public List<RoleDto> GetRoles()
    {
        return mapper.Map<List<RoleDto>>(roles.GetAll());
    }

    // Admin sees everyone. Faculty sees students only.
    public List<UserDto> GetAll(string role)
    {
        var users = this.users.GetAll();

        if (role == "Faculty")
            users = users.Where(u => u.Role.RoleName == "Student").ToList();

        users = users.OrderBy(u => u.Id).ToList();
        return mapper.Map<List<UserDto>>(users);
    }

    // A student can only see their own details.
    public UserDto GetById(int id, int currentUserId, string role)
    {
        var user = this.users.GetById(id);
        if (user == null)
            throw new Exception("User not found");

        if (role == "Student" && user.Id != currentUserId)
            throw new Exception("You do not have permission");

        if (role == "Faculty" && user.Role.RoleName != "Student")
            throw new Exception("You do not have permission");

        return this.mapper.Map<UserDto>(user);
    }

    // Admin can add any role. Faculty can add students only.
    public void Add(SaveUserDto dto, string role)
    {
        var newRole = this.roles.GetById(dto.RoleId);
        if (newRole == null)
            throw new Exception("Invalid role");

        if (role == "Faculty" && newRole.RoleName != "Student")
            throw new Exception("Faculty can add students only");

        if (string.IsNullOrEmpty(dto.Password))
            throw new Exception("Password is required");

        if (this.users.UserNameExists(dto.UserName))
            throw new Exception("User name already exists");

        if (this.users.EmailExists(dto.Email))
            throw new Exception("Email already exists");

        var user = new User();
        user.UserName = dto.UserName;
        user.Email = dto.Email;
        user.RoleId = dto.RoleId;
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
        user.CreatedAt = DateTime.Now;
        user.UserDetails = this.mapper.Map<UserDetails>(dto);

        this.users.Add(user);
    }

    public void Update(int id, SaveUserDto dto)
    {
        var user = this.users.GetById(id);
        if (user == null)
            throw new Exception("User not found");

        if (this.roles.GetById(dto.RoleId) == null)
            throw new Exception("Invalid role");

        if (user.UserName != dto.UserName && this.users.UserNameExists(dto.UserName))
            throw new Exception("User name already exists");

        if (user.Email != dto.Email && this.users   .EmailExists(dto.Email))
            throw new Exception("Email already exists");

        user.UserName = dto.UserName;
        user.Email = dto.Email;
        user.RoleId = dto.RoleId;

        // empty password = keep the old one
        if (!string.IsNullOrEmpty(dto.Password))
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

        if (user.UserDetails == null)
            user.UserDetails = this.mapper.Map<UserDetails>(dto);
        else
            this.mapper.Map(dto, user.UserDetails);

        this.users.Update(user);
    }

    public void Delete(int id, int currentUserId)
    {
        if (id == currentUserId)
            throw new Exception("You cannot delete your own account");

        var user = this.users.GetById(id);
        if (user == null)
            throw new Exception("User not found");

        if (this.users.HasAttendance(id))
            throw new Exception("This user has attendance records and cannot be deleted");

        this.users.Delete(user);
    }
}