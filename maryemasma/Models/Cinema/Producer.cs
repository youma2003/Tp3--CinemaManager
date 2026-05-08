using System;
using System.Collections.Generic;

namespace maryemasma.Models.Cinema;

public partial class Producer
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Nationality { get; set; } = null!;

    public string Email { get; set; } = null!;

    public virtual ICollection<Table> Tables { get; set; } = new List<Table>();
}
