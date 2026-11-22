using System;
using System.Collections.Generic;

namespace Entities.Models.ECommerce;

public partial class ProblemReportType
{
    public long Id { get; set; }

    public string ProblemReportTypeName { get; set; } = null!;

    public virtual ICollection<ReportType> ReportTypes { get; set; } = new List<ReportType>();
}
