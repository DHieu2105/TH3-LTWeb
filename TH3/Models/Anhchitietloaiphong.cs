using System;
using System.Collections.Generic;

namespace TH3.Models;

public partial class Anhchitietloaiphong
{
    public string MaLp { get; set; } = null!;

    public string MaAnh { get; set; } = null!;

    public string? AnhChiTiet { get; set; }

    public virtual Phong MaLpNavigation { get; set; } = null!;
}
