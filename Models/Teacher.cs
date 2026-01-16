namespace practice_project.Models
{
    public class Teacher
    {
        public int TeacherId { get; set; }
        public string TeacherName { get; set; }
        public int SubjectId { get; set; }

        // Optional (for display)
        public string SubjectName { get; set; }
    }
}
