namespace UlesanneteHaldur.Models.Haldur
{
    public class HaldurDeleteViewModel
    {
        public Guid Id { get; set; }
        public string HomeworkAssignments { get; set; }
        public string Subject { get; set; }
        public DateTime Date { get; set; } = DateTime.Today;
    }
}
