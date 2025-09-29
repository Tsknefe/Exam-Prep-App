namespace Exam.Infrastructure.Entities
{
    public class User
    {
        public int Id { get; set; }                      
        public string Username { get; set; } = "";       
        public string Email { get; set; } = "";         
        public string PasswordHash { get; set; } = "";
        public ICollection<Exam.Domain.ExamEntity> Exams { get; set; } = new List<Exam.Domain.ExamEntity>();
    }
}
