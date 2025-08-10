using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace TuVanTrucTuyen.Models;

public class TuVan
{
    [Key]
    public int MaTuVan { get; set; }

    [ForeignKey("ChuyenGia"), Required]
    public int MaChuyenGia { get; set; }

    [ForeignKey("NguoiDung"), Required]
    public int? MaNguoiDung { get; set; }

    [Required, MaxLength(50)]
    public string TrangThai { get; set; }

    [Required]
    public DateTime ThoiGianBatDau { get; set; }

    [Required]
    public DateTime ThoiGianKetThuc { get; set; }

    public ChuyenGia ChuyenGia { get; set; }
    public NguoiDung? NguoiDung { get; set; }

    public ICollection<TinNhan> TinNhans { get; set; }
    public ThanhToan ThanhToan { get; set; }
    public DanhGia DanhGia { get; set; }
}
