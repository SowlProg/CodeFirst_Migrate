using System.Text.RegularExpressions;

namespace Exam.Models
{
    public class Department
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public decimal Financing { get; set; }
        public int BuildingId { get; set; }
        public Building? Building { get; set; }
        public int FacultyId { get; set; }
        public Faculty? Faculty { get; set; }
        public ICollection<Group>? Groups { get; set; }
    }
}