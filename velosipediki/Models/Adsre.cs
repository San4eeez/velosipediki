using System;
using System.Collections.Generic;

namespace velosipediki.Models;

public partial class Adsre
{
    public int Id { get; set; }

    public string? Pvz { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
