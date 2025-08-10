using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;
using TuVanTrucTuyen.Models;
namespace TuVanTrucTuyen.Models;


public class DichVu
{
    [Key]
    public int MaDichVu { get; set; }

    [Required, MaxLength(100)]
    public string TenDichVu { get; set; }

    public string MoTa { get; set; }

    public ICollection<ChuyenGia> ChuyenGias { get; set; }
}