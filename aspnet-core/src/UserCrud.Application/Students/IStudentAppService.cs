using Abp.Application.Services;
using Abp.Application.Services.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserCrud.Students.Dtos;

namespace UserCrud.Students
{
    public interface IStudentAppService : IApplicationService
    {  
        Task<ListResultDto<StudentDto>> GetAllAsync();

        Task<StudentDto> GetByIdAsync(EntityDto<long> input);

        Task CreateAsync(CreateStudentDto input);

        Task UpdateAsync(UpdateStudentDto input);

        Task DeleteAsync(EntityDto<long> input);
    }
}
