using AttendanceEase.Application.DTOs;
using AttendanceEase.Domain.Entities;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace AttendanceEase.Application.Mapping
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            // User Mapping
            CreateMap<User, UserDto>()
                .ForMember(dest => dest.Password,
                    opt => opt.Ignore())
                .ForMember(dest => dest.RoleName,
                    opt => opt.MapFrom(src => src.Role != null
                        ? src.Role.RoleName
                        : null))
                .ForMember(dest => dest.UserDetails,
                    opt => opt.MapFrom(src => src.UserDetails));

            CreateMap<UserDto, User>()
                .ForMember(dest => dest.PasswordHash,
                    opt => opt.Ignore())
                .ForMember(dest => dest.Role,
                    opt => opt.Ignore());

            // User Details Mapping
            CreateMap<UserDetails, UserDetailsDto>().ReverseMap();

            // Role Mapping
            CreateMap<Role, RoleDto>().ReverseMap();

            // Attendance Mapping
            CreateMap<Attendance, AttendanceDto>().ReverseMap();
        }
    }
}
