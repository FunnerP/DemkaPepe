using System;
using System.Collections.Generic;

namespace demkaPepe.models;

public partial class Manufacturer
{
    public string Name { get; set; } = null!;

    public DateOnly? StartDate { get; set; }

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
