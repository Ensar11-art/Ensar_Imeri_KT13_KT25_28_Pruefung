using System;
using System.Collections.Generic;

namespace StundenplanDB.Models;

public partial class Klasse
{
    public int KlasseId { get; set; }

    public string KlassenName { get; set; } = null!;

    public virtual ICollection<Stundenplaneintrag> Stundenplaneintrags { get; set; } = new List<Stundenplaneintrag>();
}
