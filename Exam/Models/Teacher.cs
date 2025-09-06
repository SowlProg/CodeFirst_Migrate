namespace Exam.Models
{
    public class Teacher
    {
        public int Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public decimal Salary { get; set; }
        public bool IsProfessor { get; set; }
        public ICollection<Lecture>? Lectures { get; set; }
    }
}