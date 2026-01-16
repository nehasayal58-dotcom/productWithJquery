using Dapper;
using practice_project.Models;

namespace practice_project.Data.Repositories
{
    public class TeacherRepository:ITeacherRepository
    {
        private readonly DapperContext _context;

        public TeacherRepository(DapperContext context)
        {
            _context = context;
        }

        public List<Teacher> GetAll()
        {
            var sql = @"SELECT t.TeacherId, t.TeacherName, t.SubjectId, s.SubjectName
                    FROM Teachers t
                    INNER JOIN Subjects s ON t.SubjectId = s.SubjectId";

            using var conn = _context.CreateConnection();
            return conn.Query<Teacher>(sql).ToList();   
        }

        public void Add(Teacher teacher)
        {
            var sql = @"INSERT INTO Teachers (TeacherName, SubjectId)
                    VALUES (@TeacherName, @SubjectId)";
            using var conn = _context.CreateConnection();
            conn.Execute(sql, teacher);
        }
    }
}
