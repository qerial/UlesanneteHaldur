using System;
using System.Collections.Generic;
using System.Text;

namespace Ulesannete.Core.Domain
{
    public class Haldur
    {
        public Guid Id { get; set; }
        public string HomeworkAssignments { get; set; }
        public string Subject { get; set; }
        public DateTime Date { get; set; }

    }
}
