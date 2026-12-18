using System.ComponentModel.DataAnnotations;

namespace UlesanneteHaldur.Models.Haldur
{
    public class HaldurUpdateViewModel
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Kodutöö kirjeldus on kohustuslik!")]
        public string HomeworkAssignments { get; set; }

        [Required(ErrorMessage = "Õppeaine on kohustuslik!")]
        public string Subject { get; set; }

        [Required(ErrorMessage = "Kuupäev on kohustuslik!")]
        public DateTime Date { get; set; }
    }
}
