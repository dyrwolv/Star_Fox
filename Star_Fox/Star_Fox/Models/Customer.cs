using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace Star_Fox.Models;

public partial class Customer
{
    public int CustomerId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string Email { get; set; } = null!;

    [NotMapped]
    public bool Selected { get; set; }

}
