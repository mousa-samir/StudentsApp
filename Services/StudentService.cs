using StudentsApp.Models;
using StudentsApp.Repositories;

namespace StudentsApp.Services;

public class StudentService : IStudentService
{
    private readonly IStudentRepository _repository;

    public StudentService(IStudentRepository repository)
    {
        _repository = repository;
    }

    public Task<IEnumerable<Student>> GetAllStudentsAsync()
        => _repository.GetAllAsync();

    public Task<Student?> GetStudentByIdAsync(int id)
        => _repository.GetByIdAsync(id);

    public Task CreateStudentAsync(Student student)
    {
        student.EnrollmentDate = student.EnrollmentDate == default
            ? DateTime.Today
            : student.EnrollmentDate;

        return _repository.AddAsync(student);
    }

    public Task UpdateStudentAsync(Student student)
        => _repository.UpdateAsync(student);

    public Task DeleteStudentAsync(int id)
        => _repository.DeleteAsync(id);

    public Task<bool> StudentExistsAsync(int id)
        => _repository.ExistsAsync(id);
}
