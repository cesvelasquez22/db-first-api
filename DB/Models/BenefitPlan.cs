using System;
using System.Collections.Generic;

namespace DB.Models;

public partial class BenefitPlan
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<EmployeeBenefitPlan> EmployeeBenefitPlans { get; set; } = new List<EmployeeBenefitPlan>();
}
