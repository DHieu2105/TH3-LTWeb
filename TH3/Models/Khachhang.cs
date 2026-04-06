using System;
using System.Collections.Generic;

namespace TH3.Models;

public partial class Khachhang
{
    public string MaKh { get; set; } = null!;

    public string TenKh { get; set; } = null!;

    public string Diachi { get; set; } = null!;

    public string Dienthoai { get; set; } = null!;

    public string? Cccd { get; set; }

    public bool? Gioitinh { get; set; }

    public DateOnly? NgaySinh { get; set; }

    public virtual ICollection<Phieudat> Phieudats { get; set; } = new List<Phieudat>();
}
