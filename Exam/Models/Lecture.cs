namespace Exam.Models
{
    public class Lecture
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public int WeekNumber { get; set; }
        public int SubjectId { get; set; }
        public Subject? Subject { get; set; }
        public int TeacherId { get; set; }
        public Teacher? Teacher { get; set; }
        public int GroupId { get; set; }
        public Group? Group { get; set; }
    }
}