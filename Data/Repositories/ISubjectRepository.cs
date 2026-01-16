using practice_project.Models;

namespace practice_project.Data.Repositories
{
    public interface ISubjectRepository
    {
        List<Subject> GetAll();
        Subject GetById(int id);
        void Add(Subject subject);
        void Update(Subject subject);
        void Delete(int id);
    }
}
