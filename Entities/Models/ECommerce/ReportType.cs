using System;
using System.Collections.Generic;

namespace Entities.Models.ECommerce;

public partial class ReportType
{
    public long Id { get; set; }

    public long ProblemReportTypeId { get; set; }

    public string ReportTypeName { get; set; } = null!;

    public virtual ProblemReportType ProblemReportType { get; set; } = null!;

    public virtual ICollection<ProblemReport> ProblemReports { get; set; } = new List<ProblemReport>();
}
