using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Shared.Dto.Common;

public class ReportTypeDto
{
    public long Id { get; set; }

    public long ProblemReportTypeId { get; set; }

    public string ReportTypeName { get; set; } = null!;
}
