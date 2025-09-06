namespace Exam.Models
{
    public class Group
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int Year { get; set; }
        public int DepartmentId { get; set; }
        public Department? Department { get; set; }
        public ICollection<Student>? Students { get; set; }
        public ICollection<Lecture>? Lectures { get; set; }
        public ICollection<GroupCurator>? GroupCurators { get; set; }
    }
}