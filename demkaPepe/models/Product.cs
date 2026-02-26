using System;
using System.Collections.Generic;

namespace demkaPepe.models;

public partial class Product
{
    public string Title { get; set; } = null!;

    public string? MainImagePath { get; set; }

    public string ManufacturerName { get; set; } = null!;

    public bool IsActive { get; set; }

    public decimal Cost { get; set; }

    public string? Description { get; set; }

    public virtual Manufacturer ManufacturerNameNavigation { get; set; } = null!;

    public virtual ICollection<ProductSale> ProductSales { get; set; } = new List<ProductSale>();
}
