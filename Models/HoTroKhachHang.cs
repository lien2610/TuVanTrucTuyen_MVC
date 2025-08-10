using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace TuVanTrucTuyen.Models;


public class HoTroKhachHang
{
    [Key]
    public int MaHoTro { get; set; }

    [ForeignKey("NguoiDung")]
    public int MaNguoiDung { get; set; }
    // Đảm bảo trường này có thuộc tính [Required]

    public required string Ten { get; set; }
    public required string Email { get; set; }

    [Required, MaxLength(255)]
    public required string LoaiVanDe { get; set; }

    public required string MoTa { get; set; }

    [MaxLength(50)]
    public required string TrangThai { get; set; }

    public required NguoiDung NguoiDung { get; set; }

}
