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
    public class UserDetailsService : IUserDetailsService
    {
        private readonly IUserDetailsRepository userDetailsRepository;
        private readonly IMapper mapper;

        public UserDetailsService(IUserDetailsRepository userDetailsRepository,IMapper mapper)
        {
            this.userDetailsRepository = userDetailsRepository;
            this.mapper = mapper;
        }
        public int AddUserDetails(UserDetailsDto userDetailsDto)
        {
            var userDetails = mapper.Map<UserDetails>(userDetailsDto);
            var userDetailsId = userDetailsRepository.AddUserDetails(userDetails);
            return userDetailsId;
        }

        public bool DeleteUserDetails(int id)
        {
            var result = userDetailsRepository.DeleteUserDetails(id);
            return result;
        }

        public List<UserDetailsDto> GetAllUserDetails()
        {
           var userDetailsList = userDetailsRepository.GetAllUserDetails();
            var userDetailsDtoList = mapper.Map<List<UserDetailsDto>>(userDetailsList);
            return userDetailsDtoList;
        }

        public UserDetailsDto GetUserDetailsById(int id)
        {
            var userDetails = userDetailsRepository.GetUserDetailsById(id);
            var userDetailsDto = mapper.Map<UserDetailsDto>(userDetails);
            return userDetailsDto;
        }
        

        public UserDetailsDto UpdateUserDetails(UserDetailsDto userDetailsDto)
        {
            var userDetails = mapper.Map<UserDetails>(userDetailsDto);
            var updatedUserDetails = userDetailsRepository.UpdateUserDetails(userDetails);
            var updatedUserDetailsDto = mapper.Map<UserDetailsDto>(updatedUserDetails);
            return updatedUserDetailsDto;
        }
    }
}
