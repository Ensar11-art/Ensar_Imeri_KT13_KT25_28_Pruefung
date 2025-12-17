using System;
using System.Collections.Generic;

namespace StundenplanDB.Models;

public partial class Stundenplaneintrag
{
    public int StundenplanId { get; set; }

    public int KlasseId { get; set; }

    public int LehrerId { get; set; }

    public int SchulzimmerId { get; set; }

    public DateOnly Datum { get; set; }

    public TimeOnly Uhrzeit { get; set; }

    public virtual Klasse Klasse { get; set; } = null!;

    public virtual Lehrer Lehrer { get; set; } = null!;

    public virtual Schulzimmer Schulzimmer { get; set; } = null!;
}
