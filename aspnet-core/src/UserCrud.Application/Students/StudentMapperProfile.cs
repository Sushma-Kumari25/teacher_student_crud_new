using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserCrud.Students.Dtos;

namespace UserCrud.Students
{
    internal class StudentMapperProfile : Profile
    {
        public StudentMapperProfile()
        {
            CreateMap<Student, StudentDto>()
                .ForMember(
                    dest => dest.TeacherName,
                    opt => opt.MapFrom(src => src.Teacher.Name)
                );

            // Create DTO → Entity
            CreateMap<CreateStudentDto, Student>();

            // Update DTO → Entity
            CreateMap<UpdateStudentDto, Student>();
        }
    }
}
