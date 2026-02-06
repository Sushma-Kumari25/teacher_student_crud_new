using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserCrud.Students.Dtos;

namespace UserCrud.Students
{
    public class StudentAppService : ApplicationService, IStudentAppService
    {
        private readonly IRepository<Student, long> _studentRepository;

        public StudentAppService(IRepository<Student, long> studentRepository)
        {
            _studentRepository = studentRepository;
        }

        // ✅ Get All Students with TeacherName
        public async Task<ListResultDto<StudentDto>> GetAllAsync()
        {
            var students = await _studentRepository
                .GetAllIncluding(x => x.Teacher)
                .ToListAsync();

            return new ListResultDto<StudentDto>(
                ObjectMapper.Map<List<StudentDto>>(students)
            );
        }


        // ✅ Get Student By Id
        public async Task<StudentDto> GetByIdAsync(EntityDto<long> input)
        {
            var student = await _studentRepository
                .GetAll()
                .Include(s => s.Teacher)
                .FirstOrDefaultAsync(x => x.Id == input.Id);

            return ObjectMapper.Map<StudentDto>(student);
        }

        // ✅ Create Student
        public async Task CreateAsync(CreateStudentDto input)
        {
            var student = ObjectMapper.Map<Student>(input);

            await _studentRepository.InsertAsync(student);
        }

        // ✅ Update Student
        public async Task UpdateAsync(UpdateStudentDto input)
        {
            var student = await _studentRepository.GetAsync(input.Id);

            ObjectMapper.Map(input, student);

            await _studentRepository.UpdateAsync(student);
        }

        // ✅ Delete Student
        public async Task DeleteAsync(EntityDto<long> input)
        {
            await _studentRepository.DeleteAsync(input.Id);
        }
    }
}






