using System;
using System.Collections.Generic;

namespace _1C36JT_FURAN.Models;

public partial class List
{
    public int Id { get; set; }

    public string Type { get; set; } = null!;

    public int Amount { get; set; }

    public string Date { get; set; } = null!;

    public string Time { get; set; } = null!;

    public string? Memo { get; set; }
}
