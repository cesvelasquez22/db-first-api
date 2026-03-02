using System;
using System.Collections.Generic;

namespace DB.Models;

public partial class EmployeeBenefitPlan
{
    public int Id { get; set; }

    public int EmployeeId { get; set; }

    public int BenefitPlanId { get; set; }

    public virtual BenefitPlan BenefitPlan { get; set; } = null!;

    public virtual Employee Employee { get; set; } = null!;

    public virtual ICollection<EmployeeBenefitPlanDependent> EmployeeBenefitPlanDependents { get; set; } = new List<EmployeeBenefitPlanDependent>();
}
