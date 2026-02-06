using Abp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserCrud.Teachers;

namespace UserCrud.Students
{
    public class Student : Entity<long>
    {
        [Required]
        public string Name { get; set; }

        // FK Column
        public long TeacherId { get; set; }

        [ForeignKey("TeacherId")]
        public Teacher Teacher { get; set; }

    }
}
