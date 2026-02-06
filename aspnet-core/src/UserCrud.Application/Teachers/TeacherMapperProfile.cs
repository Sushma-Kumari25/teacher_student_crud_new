using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserCrud.Teachers.Dtos;

namespace UserCrud.Teachers
{
    internal class TeacherMapperProfile : Profile
    {
        public TeacherMapperProfile()
        {
            CreateMap<Teacher, TeacherDto>();

            CreateMap<CreateTeacherDto, Teacher>();

            CreateMap<UpdateTeacherDto, Teacher>();
        }
    }
}
