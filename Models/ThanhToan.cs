using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace TuVanTrucTuyen.Models;

public class ThanhToan
{
    [Key]
    public int MaThanhToan { get; set; }

    [ForeignKey("TuVan"), Required]
    public int MaTuVan { get; set; }

    [Required]
    public DateTime NgayThanhToan { get; set; }

    [Required, Range(0, 1000000)]
    public decimal SoTien { get; set; }

    [Required, MaxLength(50)]
    public string PhuongThucThanhToan { get; set; }

    [Required, MaxLength(50)]
    public string TrangThai { get; set; }

    public TuVan TuVan { get; set; }
}