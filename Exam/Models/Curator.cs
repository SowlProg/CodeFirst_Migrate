namespace Exam.Models
{
    public class Curator
    {
        public int Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public ICollection<GroupCurator>? GroupCurators { get; set; }
    }
}