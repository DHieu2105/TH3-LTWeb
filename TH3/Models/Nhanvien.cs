using System;
using System.Collections.Generic;

namespace TH3.Models;

public partial class Nhanvien
{
    public string MaNv { get; set; } = null!;

    public string? TenNv { get; set; }

    public string? SoCccd { get; set; }

    public string? Sdt { get; set; }

    public DateOnly? NgaySinh { get; set; }

    public bool? Gioitinh { get; set; }

    public string? ChucVu { get; set; }

    public string? AnhChanDung { get; set; }

    public virtual ICollection<Hoadontt> Hoadontts { get; set; } = new List<Hoadontt>();
}
