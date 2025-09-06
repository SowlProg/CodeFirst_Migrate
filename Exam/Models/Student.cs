namespace Exam.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public int Rating { get; set; }
        public int GroupId { get; set; }
        public Group? Group { get; set; }
    }
}