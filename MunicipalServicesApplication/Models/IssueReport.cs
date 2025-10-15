using System;

namespace MunicipalServicesApplication.Models
{
    public class IssueReport
    {
        public Guid ReportId { get; set; }
        public string Location { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }
        public string AttachedFilePath { get; set; }
        public DateTime DateReported { get; set; }
        public string Status { get; set; }

        public IssueReport()
        {
            ReportId = Guid.NewGuid();
            DateReported = DateTime.Now;
            Status = "Submitted";
        }
    }
}