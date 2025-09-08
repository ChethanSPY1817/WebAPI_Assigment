using AutoMapper;
using CourseManagementAPI.Entities;

namespace CourseManagementAPI.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Course, CourseDto>().ReverseMap();
            CreateMap<CourseCreateDto, Course>();
            CreateMap<Student, StudentDto>().ReverseMap();
            CreateMap<StudentCreateDto, Student>();
        }
    }
}
