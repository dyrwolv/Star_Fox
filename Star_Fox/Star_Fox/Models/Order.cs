using System;
using System.Collections.Generic;

namespace Star_Fox.Models;

public partial class Order
{
    public int OrderId { get; set; }

    public int CustomerId { get; set; }

    public int ProductId { get; set; }

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public DateOnly OrderDate { get; set; }

    public virtual Product Product { get; set; } = null!;
}
