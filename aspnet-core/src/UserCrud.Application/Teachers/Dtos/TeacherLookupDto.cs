using Abp.Application.Services.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserCrud.Teachers.Dtos
{
    public class TeacherLookupDto : EntityDto<long>
    {
        public string Name { get; set; }

    }
}
