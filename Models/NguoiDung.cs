using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TuVanTrucTuyen.Models
{
    public class NguoiDung
    {
        [Key]
        public int MaNguoiDung { get; set; }

        [Required, MaxLength(100)]
        public string Ten { get; set; }

        [Required, MaxLength(50)]
        public required string VaiTro { get; set; }

        [Required, MaxLength(15)]
        public string SDT { get; set; }

        [Required]
        public string MatKhau { get; set; }

        public string MoTa { get; set; }

        [Required, EmailAddress, MaxLength(100)]
        public string Email { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập VerifyKey")]
        [StringLength(10, MinimumLength = 10, ErrorMessage = "VerifyKey phải đúng 10 ký tự")]
        [RegularExpression(@"^\d.{9}$", ErrorMessage = "VerifyKey phải bắt đầu bằng chữ số và đủ 10 ký tự")]
        public required string VerifyKey { get; set; }


        public string AnhDaiDien { get; set; }

        // public ICollection<TuVan> LichHen { get; set; }
        // public ICollection<HoTroKhachHang> HoTros { get; set; }
    }
}
