using System;
using System.Collections.Generic;

namespace Entities.Models.ECommerce;

public partial class ProblemReport
{
    public long Id { get; set; }

    public long ReportTypeId { get; set; }

    public long EntityId { get; set; }

    public string ReportDescription { get; set; } = null!;

    public long CreatedUser { get; set; }

    public DateTimeOffset CreatedDate { get; set; }

    public bool SolveNotification { get; set; }

    public virtual ReportType ReportType { get; set; } = null!;
}
