using api.Models;

namespace api.Services;

public class FakeDatabaseService : IDatabaseService
{
    public List<Student> GetStudents()
        => new() { new Student { StudentId = 1, FirstName = "Test", LastName = "User" } };

    public Student? GetStudentById(int id)
        => new Student { StudentId = id, FirstName = "Test", LastName = "User" };

    public void AddStudent(Student student) { }

    public void UpdateStudent(int id, Student student) { }

    public void DeleteStudent(int id) { }

    public Task<List<Dictionary<string, object?>>> QueryAsync(string storedProcedure, IDictionary<string, object?>? parameters = null)
        => Task.FromResult(new List<Dictionary<string, object?>>());
}