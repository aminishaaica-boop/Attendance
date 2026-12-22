using Attendance.Application.DTOs;
using Attendance.Domain.Entities;
using AutoMapper;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Attendance.Application.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Role, RoleDto>();

        // User (+ its Role and UserDetails) -> UserDto
        CreateMap<User, UserDto>()
            .ForMember(d => d.RoleName, o => o.MapFrom(s => s.Role.RoleName))
            .ForMember(d => d.FullName, o => o.MapFrom(s => s.UserDetails.FullName))
            .ForMember(d => d.DOB, o => o.MapFrom(s => s.UserDetails.DOB))
            .ForMember(d => d.Gender, o => o.MapFrom(s => s.UserDetails.Gender))
            .ForMember(d => d.PhoneNumber, o => o.MapFrom(s => s.UserDetails.PhoneNumber))
            .ForMember(d => d.Address, o => o.MapFrom(s => s.UserDetails.Address))
            .ForMember(d => d.Department, o => o.MapFrom(s => s.UserDetails.Department))
            .ForMember(d => d.Year, o => o.MapFrom(s => s.UserDetails.Year));

        // Form data -> UserDetails table
        CreateMap<SaveUserDto, UserDetails>();

        // Attendance
        CreateMap<AttendanceRecord, AttendanceDto>()
            .ForMember(d => d.StudentName, o => o.MapFrom(s => s.User.UserDetails.FullName));

        CreateMap<SaveAttendanceDto, AttendanceRecord>();
    }
}