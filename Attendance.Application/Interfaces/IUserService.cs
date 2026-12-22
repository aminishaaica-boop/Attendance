using Attendance.Application.DTOs;

namespace Attendance.Application.Interfaces;

public interface IUserService
{
    List<RoleDto> GetRoles();
    List<UserDto> GetAll(string role);
    UserDto GetById(int id, int currentUserId, string role);
    void Add(SaveUserDto dto, string role);
    void Update(int id, SaveUserDto dto);
    void Delete(int id, int currentUserId);
}