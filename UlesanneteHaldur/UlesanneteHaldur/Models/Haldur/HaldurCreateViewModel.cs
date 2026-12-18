using System.ComponentModel.DataAnnotations;

namespace UlesanneteHaldur.Models.Haldur
{
    public class HaldurCreateViewModel
    {
        public Guid Id { get; set; }

        [Required]
        public string HomeworkAssignments { get; set; }
        [Required]
        public string Subject { get; set; }
        [Required]
        public DateTime Date { get; set; } = DateTime.Today;
    }
}


