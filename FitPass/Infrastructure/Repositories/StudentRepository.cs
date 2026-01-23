using FitPass.Application.Interfaces.Repositories.Admin;
using FitPass.Domain.Entities;
using FitPass.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections;

namespace FitPass.Infrastructure.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly FitDbContext _context;

        public StudentRepository(FitDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Student student)
        {
            _context.Students.Add(student);
            await _context.SaveChangesAsync();
        }

        public async Task<Student> GetByIdAsync(Guid id)
        {
            var student = await _context.Students.FindAsync(id);

            if (student is null)
                throw new KeyNotFoundException("Aluno(a) não encontrado(a).");

            return student;
        }

        public async Task<Student> GetByIdIncludingDeletedAsync(Guid id)
        {
            var student = await _context.Students
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(s => s.Id == id);

            if (student is null)
                throw new KeyNotFoundException("Aluno(a) não encontrado(a).");

            return student;
        }


        public async Task<IReadOnlyList<Student>> GetAllAsync()
        {
            return await _context.Students
                .AsNoTracking()
                .OrderBy(s => s.Name)
                .ToListAsync();
        }

        public async Task UpdateAsync(Student student)
        {
            _context.Students.Update(student);
            await _context.SaveChangesAsync();
        }

        public async Task DesactivateStudentAsync(Guid id)
        {
            var student = await _context.Students
                .FirstOrDefaultAsync(p => p.Id == id);

            if (student == null)
            {
                throw new Exception("Aluno(a) não encontrado(a).");
            }

            student.Deactivate();

            _context.Students.Update(student);
            await _context.SaveChangesAsync();
        }

        public async Task ReactiveStudentAsync(Guid id)
        {
            var student = await _context.Students
                .FirstOrDefaultAsync(p => p.Id == id);

            if (student == null)
            {
                throw new Exception("Aluno(a) não encontrado(a).");
            }

            student.Reactive();

            _context.Students.Update(student);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsByCodeAsync(int code)
        {
            return await _context.Students.AnyAsync(s => s.Code == code);
        }

        public async Task<bool> ExistsByDocumentAsync(string document)
        {
            return await _context.Students
                .AnyAsync(s => s.Document == document);
        }

        public async Task<bool> ExistsByEmailAsync(string email)
        {
            return await _context.Students
                .AnyAsync(s => s.Email == email);
        }
    }

}
