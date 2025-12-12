using System;
using System.Collections.Generic;

namespace Star_Fox.Models;

public partial class Product
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;

    public decimal UnitPrice { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
