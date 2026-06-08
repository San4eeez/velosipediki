using System;
using System.Collections.Generic;

namespace velosipediki.Models;

public partial class Order
{
    public int Id { get; set; }

    public int? TovarId { get; set; }

    public int? Kolvo { get; set; }

    public DateOnly? DateOrder { get; set; }

    public DateOnly? DateDelivery { get; set; }

    public int? DresId { get; set; }

    public int? UserId { get; set; }

    public int? Code { get; set; }

    public string? Status { get; set; }

    public virtual Adsre? Dres { get; set; }

    public virtual Tovar? Tovar { get; set; }

    public virtual User? User { get; set; }
}
