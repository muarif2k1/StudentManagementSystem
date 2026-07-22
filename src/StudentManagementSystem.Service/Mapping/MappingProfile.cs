using AutoMapper;
using StudentManagementSystem.Core.DTOs;
using StudentManagementSystem.Core.Entities;

namespace StudentManagementSystem.Service.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Student, StudentDto>();
        CreateMap<CreateStudentDto, Student>();
        CreateMap<UpdateStudentDto, Student>();
    }
}
