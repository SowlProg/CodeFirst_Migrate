namespace Exam.Models
{
    public class GroupCurator
    {
        public int GroupId { get; set; }
        public Group? Group { get; set; }
        public int CuratorId { get; set; }
        public Curator? Curator { get; set; }
    }
}