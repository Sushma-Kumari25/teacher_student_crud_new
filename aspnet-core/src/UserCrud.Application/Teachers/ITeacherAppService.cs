using Abp.Application.Services;
using Abp.Application.Services.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserCrud.Teachers.Dtos;

namespace UserCrud.Teachers
{
    public interface ITeacherAppService : IApplicationService
    {
        Task<ListResultDto<TeacherDto>> GetAllAsync();

        Task<TeacherDto> GetByIdAsync(EntityDto<long> input);

        Task CreateAsync(CreateTeacherDto input);

        Task UpdateAsync(UpdateTeacherDto input);

        Task DeleteAsync(EntityDto<long> input);

        // Dropdown Lookup
        Task<ListResultDto<TeacherLookupDto>> GetTeacherLookupAsync();
    }
}
