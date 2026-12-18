using AttendanceEase.Application.DTOs;
using AttendanceEase.Application.Interfaces;
using AttendanceEase.Domain.Entities;
using AttendanceEase.Domain.Interfaces;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;

namespace AttendanceEase.Application.Services
{
    public class RoleService:IRoleService
    {
        private readonly IRoleRepository roleRepository;
        private readonly IMapper mapper;

        public RoleService(IRoleRepository roleRepository,IMapper mapper)
        {
            this.roleRepository = roleRepository;
            this.mapper = mapper;
        }

        public int AddRole(RoleDto roleDto)
        {
            var role = mapper.Map<Role>(roleDto);
            var roleId = roleRepository.AddRole(role);
            return roleId;
        }

        public bool DeleteRole(int id)
        {
            var result = roleRepository.DeleteRole(id);
            return result;
        }

        public List<RoleDto> GetAllRoles()
        {
            var roleList = roleRepository.GetAllRoles();
            var roleDtoList = mapper.Map<List<RoleDto>>(roleList);
            return roleDtoList;
        }

        public RoleDto GetRoleById(int id)
        {
            var role = roleRepository.GetRoleById(id);
            var roleDto = mapper.Map<RoleDto>(role);
            return roleDto;
        }

        public RoleDto UpdateRole(RoleDto roleDto)
        {
            var role = mapper.Map<Role>(roleDto);
            var updatedRole = roleRepository.UpdateRole(role);
            var updatedRoleDto = mapper.Map<RoleDto>(updatedRole);
            return updatedRoleDto;
        }
    }
}
