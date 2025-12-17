using System;
using System.Collections.Generic;

namespace StundenplanDB.Models;

public partial class Lehrer
{
    public int LehrerId { get; set; }

    public string LehrerName { get; set; } = null!;

    public virtual ICollection<Stundenplaneintrag> Stundenplaneintrags { get; set; } = new List<Stundenplaneintrag>();
}
