using System;
using System.Collections.Generic;

namespace TH3.Models;

public partial class Chitietphongdat
{
    public string MaBooking { get; set; } = null!;

    public int Slphong { get; set; }

    public string MaLp { get; set; } = null!;

    public virtual Phieudat MaBookingNavigation { get; set; } = null!;

    public virtual Loaiphong MaLpNavigation { get; set; } = null!;
}
