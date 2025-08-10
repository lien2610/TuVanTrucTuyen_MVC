using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace TuVanTrucTuyen.Models
{
    public class ChuyenGia
    {
        [Key]
        public int MaChuyenGia { get; set; }

        [ForeignKey("NguoiDung"), Required]
        public int MaNguoiDung { get; set; }

        [ForeignKey("DichVu"), Required]
        public int MaDichVu { get; set; }

        public string KinhNghiem { get; set; }
        public string MoTa { get; set; }

        [Required, Range(0, 1000000)]
        public decimal PhiTuVan { get; set; }

        public NguoiDung NguoiDung { get; set; }
        public DichVu DichVu { get; set; }
        public TuVan TuVan { get; set; }
    }
}
