using System;
using System.Collections.Generic;

namespace demkaPepe.models;

public partial class ProductSale
{
    public int Id { get; set; }

    public string ProductName { get; set; } = null!;

    public int? Quantity { get; set; }

    public DateTime? SaleDate { get; set; }

    public virtual Product ProductNameNavigation { get; set; } = null!;
}
