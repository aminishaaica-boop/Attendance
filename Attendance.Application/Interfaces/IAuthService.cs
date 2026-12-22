using Attendance.Application.DTOs;

namespace Attendance.Application.Interfaces;

public interface IAuthService
{
    LoginResponseDto Login(LoginDto dto);
    void Setup(SaveUserDto dto);
}