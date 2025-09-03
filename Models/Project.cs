using System.ComponentModel.DataAnnotations;

namespace APITestToday.Models
{
    public class Project
    {
        public int ProjectId { get; set; }
        public string Title { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public ICollection<Employee> Employees { get; set; }

    }
}
