using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserCrud.Students.Dtos
{
    public class UpdateStudentDto
    {
        public long Id { get; set; }

        
        public string Name { get; set; }

       
        public long TeacherId { get; set; }
    }
}
