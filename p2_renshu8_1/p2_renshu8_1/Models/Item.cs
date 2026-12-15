using System;
using System.Collections.Generic;

namespace p2_renshu8_1.Models;

public partial class Item
{
    public int ItemId { get; set; }

    public string? ItemName { get; set; }

    public int? ItemPrice { get; set; }
}
