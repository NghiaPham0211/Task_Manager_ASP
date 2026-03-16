using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Task_Manger.Models;

public partial class CongViec
{
    public int MaCongViec { get; set; }

    public string? NgayThucHien { get; set; }

    public string? NoiDung { get; set; }

    public string? TenDangNhap { get; set; }
    [JsonIgnore]
    public virtual User? TenDangNhapNavigation { get; set; }
}
