using Abp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserCrud.Students;

namespace UserCrud.Teachers
{
    public class Teacher : Entity<long>
    {
     
            [Required]
            public string Name { get; set; }

            public List<Student> Students { get; set; }
        }
    }

