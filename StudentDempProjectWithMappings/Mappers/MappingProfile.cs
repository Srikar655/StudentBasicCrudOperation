using AutoMapper;
using StudentDempProjectWithMappings.DTOS;
using StudentDempProjectWithMappings.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace StudentDempProjectWithMappings.Mappers
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Map from the Student entity to the StudentDto (for GET requests)
            CreateMap<Student, StudentDto>();

            // Map from the StudentDto to the Student entity (for POST/PUT requests)
            CreateMap<StudentDto, Student>();
        }
    }
}
