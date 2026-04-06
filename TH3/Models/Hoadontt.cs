using System;
using System.Collections.Generic;

namespace TH3.Models;

public partial class Hoadontt
{
    public string MaHdtt { get; set; } = null!;

    public string MaBooking { get; set; } = null!;

    public DateTime? NgayTt { get; set; }

    public DateTime? NgayLapHd { get; set; }

    public string PhuongthucTt { get; set; } = null!;

    public string MaNv { get; set; } = null!;

    public string? Ghichu { get; set; }

    public virtual Phieudat MaBookingNavigation { get; set; } = null!;

    public virtual Nhanvien MaNvNavigation { get; set; } = null!;
}
