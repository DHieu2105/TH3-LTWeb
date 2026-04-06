using System;
using System.Collections.Generic;

namespace TH3.Models;

public partial class Phieuthue
{
    public string MaPt { get; set; } = null!;

    public string MaBooking { get; set; } = null!;

    public DateTime? ThoigianlapPt { get; set; }

    public DateTime? Thoigiancheckout { get; set; }

    public DateTime? Thoigiancheckin { get; set; }

    public double? Kmphong { get; set; }

    public string? Maphong { get; set; }

    public string? AnhCccdkhach1 { get; set; }

    public string? AnhCccdkhach2 { get; set; }

    public string? AnhCccdkhach3 { get; set; }

    public string? AnhCccdkhach4 { get; set; }

    public virtual Phieudat MaBookingNavigation { get; set; } = null!;

    public virtual Phong? MaphongNavigation { get; set; }
}
