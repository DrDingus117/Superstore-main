namespace api.Services;

using api.Models;

public interface IDatabaseService
{
    List<Student> GetStudents();
    Student? GetStudentById(int id);
    void AddStudent(Student student);
    void UpdateStudent(int id, Student student);
    void DeleteStudent(int id);
    Task<List<Dictionary<string, object?>>> QueryAsync(string storedProcedure, IDictionary<string, object?>? parameters = null);
}
