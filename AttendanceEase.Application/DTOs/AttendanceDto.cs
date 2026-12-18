using System;
using System.Collections.Generic;
using System.Text;

namespace AttendanceEase.Application.DTOs
{
    public class AttendanceDto
    {
        public int AttendanceID { get; set; }

        public int UserID { get; set; }

        public DateTime Date { get; set; }

        public string Status { get; set; }

        public string Course { get; set; }

        public int RecordedBy { get; set; }
        public string? RecordedByRoleName { get; set; }
    }
}
