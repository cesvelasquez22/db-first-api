using System;
using System.Collections.Generic;

namespace DB.Models;

public partial class EmployeeDependentBenefitPlan
{
    public int Id { get; set; }

    public int EmployeeDependentId { get; set; }

    public int BenefitPlanId { get; set; }

    public virtual BenefitPlan BenefitPlan { get; set; } = null!;

    public virtual EmployeeDependent EmployeeDependent { get; set; } = null!;
}
