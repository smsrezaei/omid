using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Shared.Dto.ProblemReport
{
    public class ProblemReportResponseDto
    {
        public long Id { get; set; }

        public long ReportTypeId { get; set; }

        public long EntityId { get; set; }

        public string ReportDescription { get; set; } = null!;

        public long CreatedUser { get; set; }

        public DateTimeOffset CreatedDate { get; set; }

        public bool SolveNotification { get; set; }
    }
}
