using System;
using System.Collections.Generic;

namespace maryemasma.Models.Cinema;

public partial class Table
{
    public int Id { get; set; }

    public string Title { get; set; } = null!;

    public string Genre { get; set; } = null!;

    public int ProducerId { get; set; }

    public virtual Producer? Producer { get; set; } 
}
