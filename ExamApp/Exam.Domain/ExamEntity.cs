namespace Exam.Domain
{
    public class ExamEntity
    {
        public int Id { get; set; }                   
        public string Title { get; set; } = "";         
        public DateTime Date { get; set; }              
        public int OwnerUserId { get; set; }

    }
}
