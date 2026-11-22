using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Shared.Dto.ReportType
{
    public class ReportTypeResponseDto
    {
        public long Id { get; set; }

        public long ProblemReportTypeId { get; set; }

        public string ReportTypeName { get; set; } = null!;
    }
}
