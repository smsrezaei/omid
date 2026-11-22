using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Shared.Dto.ProblemReportType
{
    public class ProblemReportTypeResponseDto
    {
        public long Id { get; set; }

        public string ProblemReportTypeName { get; set; } = null!;
    }
}
