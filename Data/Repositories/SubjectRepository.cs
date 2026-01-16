using Dapper;
using practice_project.Models;

namespace practice_project.Data.Repositories
{
    public class SubjectRepository:ISubjectRepository
    {
        private readonly DapperContext _context;

        public SubjectRepository(DapperContext context)
        {
            _context = context;
        }

        public List<Subject> GetAll()
        {
            var sql = "SELECT * FROM Subjects";
            using var conn = _context.CreateConnection();
            return conn.Query<Subject>(sql).ToList();   
        }

        public Subject GetById(int id)
        {
            var sql = "SELECT * FROM Subjects WHERE SubjectId=@Id";
            using var conn = _context.CreateConnection();
            return conn.QueryFirstOrDefault<Subject>(sql, new { Id = id });
        }

        public void Add(Subject subject)
        {
            var sql = "INSERT INTO Subjects (SubjectName) VALUES (@SubjectName)";
            using var conn = _context.CreateConnection();
            conn.Execute(sql, subject);
        }

        public void Update(Subject subject)
        {
            var sql = "UPDATE Subjects SET SubjectName=@SubjectName WHERE SubjectId=@SubjectId";
            using var conn = _context.CreateConnection();
            conn.Execute(sql, subject);
        }

        public void Delete(int id)
        {
            var sql = "DELETE FROM Subjects WHERE SubjectId=@Id";
            using var conn = _context.CreateConnection();
            conn.Execute(sql, new { Id = id });
        }
    }
}
