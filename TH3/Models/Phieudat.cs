using System;
using System.Collections.Generic;

namespace TH3.Models;

public partial class Phieudat
{
    public string MaBooking { get; set; } = null!;

    public decimal? Tiendatcoc { get; set; }

    public DateOnly? NgayDenDukien { get; set; }

    public DateOnly? NgayDiDuKien { get; set; }

    public string? Phuongthucdatcoc { get; set; }

    public string? MaKh { get; set; }

    public virtual ICollection<Chitietphongdat> Chitietphongdats { get; set; } = new List<Chitietphongdat>();

    public virtual ICollection<Hoadontt> Hoadontts { get; set; } = new List<Hoadontt>();

    public virtual Khachhang? MaKhNavigation { get; set; }

    public virtual ICollection<Phieuthue> Phieuthues { get; set; } = new List<Phieuthue>();
}
