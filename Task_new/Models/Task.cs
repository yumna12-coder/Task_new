using System.ComponentModel.DataAnnotations.Schema;

namespace Task_new.Models
{
    public class Task
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }

        [ForeignKey("status")]
        public long StatusId { get; set; }
        public Lookup status { get; set; }

        [ForeignKey("User")]
        public long userId { get; set; }
        public User User { get; set; }

    }
}
