using System;
using System.Collections.Generic;

namespace TH3.Models;

public partial class Phong
{
    public string Maphong { get; set; } = null!;

    public string MaLp { get; set; } = null!;

    public string? TinhTrang { get; set; }

    public int? SoNgayThue { get; set; }

    public string? AnhDaiDien { get; set; }

    public virtual ICollection<Anhchitietloaiphong> Anhchitietloaiphongs { get; set; } = new List<Anhchitietloaiphong>();

    public virtual Loaiphong MaLpNavigation { get; set; } = null!;

    public virtual ICollection<Phieuthue> Phieuthues { get; set; } = new List<Phieuthue>();
}
