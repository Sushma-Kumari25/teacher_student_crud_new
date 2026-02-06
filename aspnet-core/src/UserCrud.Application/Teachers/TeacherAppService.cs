using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserCrud.Teachers.Dtos;

namespace UserCrud.Teachers
{
    public class TeacherAppService : ApplicationService, ITeacherAppService
    {

        private readonly IRepository<Teacher, long> _teacherRepository;

        public TeacherAppService(IRepository<Teacher, long> teacherRepository)
        {
            _teacherRepository = teacherRepository;
        }

        // ✅ Get All Teachers
        public async Task<ListResultDto<TeacherDto>> GetAllAsync()
        {
            var teachers = await _teacherRepository.GetAllListAsync();

            return new ListResultDto<TeacherDto>(
                ObjectMapper.Map<List<TeacherDto>>(teachers)
            );
        }

        // ✅ Get Teacher By Id
        public async Task<TeacherDto> GetByIdAsync(EntityDto<long> input)
        {
            var teacher = await _teacherRepository.GetAsync(input.Id);

            return ObjectMapper.Map<TeacherDto>(teacher);
        }

        // ✅ Create Teacher
        public async Task CreateAsync(CreateTeacherDto input)
        {
            var teacher = ObjectMapper.Map<Teacher>(input);

            await _teacherRepository.InsertAsync(teacher);
        }

        // ✅ Update Teacher
        public async Task UpdateAsync(UpdateTeacherDto input)
        {
            var teacher = await _teacherRepository.GetAsync(input.Id);

            ObjectMapper.Map(input, teacher);

            await _teacherRepository.UpdateAsync(teacher);
        }

        // ✅ Delete Teacher
        public async Task DeleteAsync(EntityDto<long> input)
        {
            await _teacherRepository.DeleteAsync(input.Id);
        }

        // ✅ Lookup for Dropdown
        public async Task<ListResultDto<TeacherLookupDto>> GetTeacherLookupAsync()
        {
            var teachers = await _teacherRepository.GetAllListAsync();

            return new ListResultDto<TeacherLookupDto>(
                ObjectMapper.Map<List<TeacherLookupDto>>(teachers)
            );
        }
    }
}
