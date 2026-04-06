using System;
using System.Collections.Generic;

namespace TH3.Models;

public partial class Loaiphong
{
    public string MaLp { get; set; } = null!;

    public string? Kieuphong { get; set; }

    public double Dientich { get; set; }

    public decimal Dongiaphong { get; set; }

    public string? AnhLoaiPhong { get; set; }

    public virtual ICollection<Chitietphongdat> Chitietphongdats { get; set; } = new List<Chitietphongdat>();

    public virtual ICollection<Phong> Phongs { get; set; } = new List<Phong>();
}
