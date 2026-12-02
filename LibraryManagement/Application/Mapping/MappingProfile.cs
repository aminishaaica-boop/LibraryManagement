using AutoMapper;
using LibraryManagement.Application.DTOs;
using LibraryManagement.Domain.Entities;

namespace LibraryManagement.Application.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<User, UserDto>();
            CreateMap<Issue, IssueDto>().ReverseMap();
            CreateMap<Issue, IssueCreateDto>().ReverseMap();
        }
    }
}