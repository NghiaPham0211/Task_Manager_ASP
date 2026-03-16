using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Task_Manger.Models;

public partial class User
{
    public string TenDangNhap { get; set; } = null!;

    public string? MatKhau { get; set; }
    [JsonIgnore]

    public virtual ICollection<CongViec> CongViecs { get; set; } = new List<CongViec>();
}
