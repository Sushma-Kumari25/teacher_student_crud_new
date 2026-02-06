using Abp.Application.Services.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserCrud.Students.Dtos
{
    public class StudentDto : EntityDto<long>

    {
        public string Name { get; set; }

        public long TeacherId { get; set; }

        public string TeacherName { get; set; }
    }
}
