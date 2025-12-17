using System;
using System.Collections.Generic;

namespace StundenplanDB.Models;

public partial class Schulzimmer
{
    public int SchulzimmerId { get; set; }

    public string ZimmerBezeichnung { get; set; } = null!;

    public virtual ICollection<Stundenplaneintrag> Stundenplaneintrags { get; set; } = new List<Stundenplaneintrag>();
}
