using practice_project.Models;

namespace practice_project.Data.Repositories
{
    public interface ITeacherRepository
    {
        
        List<Teacher> GetAll();
        void Add(Teacher teacher);
    }
}
