using System.Diagnostics;
using System.Net;
using System.Net.Mail;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TuVanTrucTuyen.Models;

namespace TuVanTrucTuyen.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

       public IActionResult Index()
        {
            var chuyenGias = _context.ChuyenGia
                .Include(cg => cg.NguoiDung)
                .Include(cg => cg.DichVu)
                .OrderBy(cg => cg.MaChuyenGia)
                .Take(3)
                .ToList();

            ViewBag.ChuyenGias = chuyenGias;

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId != null)
            {
                var user = _context.NguoiDung.FirstOrDefault(u => u.MaNguoiDung.ToString() == userId);
                return View(user);
            }

            return View();
        }


        [HttpPost]
        public async Task<IActionResult> DangKyChuyenGia(string Ten, string Email, string MoTa)
        {
            if (string.IsNullOrEmpty(Ten) || string.IsNullOrEmpty(Email) || string.IsNullOrEmpty(MoTa))
            {
                return Json(new { success = false, message = "Vui lòng nhập đầy đủ thông tin." });
            }

            if (!User.Identity.IsAuthenticated)
            {
                return Json(new { success = false, message = "Vui lòng đăng nhập để gửi yêu cầu đăng ký!" });
            }

            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (!int.TryParse(userId, out int userIdInt))
                {
                    return Json(new { success = false, message = "UserId không hợp lệ!" });
                }

                var nguoiDung = await _context.NguoiDung.FirstOrDefaultAsync(u => u.MaNguoiDung == userIdInt);
                if (nguoiDung == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy thông tin người dùng!" });
                }

                var hoTro = new HoTroKhachHang
                {
                    LoaiVanDe = "Đăng ký chuyên gia",
                    MoTa = MoTa,
                    MaNguoiDung = nguoiDung.MaNguoiDung,
                    Ten = Ten,
                    Email = Email,
                    TrangThai = "Đang xử lý",
                    NguoiDung = nguoiDung
                };

                _context.HoTroKhachHang.Add(hoTro);
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = "Gửi yêu cầu đăng ký thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Đã có lỗi xảy ra: {ex.Message}" });
            }
        }
    }
}
