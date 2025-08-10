using Microsoft.AspNetCore.Mvc;
using TuVanTrucTuyen.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using System.Security.Claims;

public class HoTroKhachHangController : Controller
{
    private readonly AppDbContext _context;

    public HoTroKhachHangController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (userId != null)
            {
                var user = _context.NguoiDung.FirstOrDefault(u => u.MaNguoiDung.ToString() == userId);
                return View(user);
            }

        return View();
    }

    [HttpPost]
    public async Task<JsonResult> Index(string loaiVanDe, string moTa, string Ten, string Email)
    {
        if (!User.Identity.IsAuthenticated)
            return Json(new { success = false, message = "Vui lòng đăng nhập để gửi yêu cầu hỗ trợ!" });

        if (string.IsNullOrEmpty(loaiVanDe) || string.IsNullOrEmpty(moTa))
            return Json(new { success = false, message = "Vui lòng nhập đầy đủ thông tin." });

        try
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userId, out int userIdInt))
                return Json(new { success = false, message = "UserId không hợp lệ!" });

            var nguoiDung = await _context.NguoiDung.FirstOrDefaultAsync(u => u.MaNguoiDung == userIdInt);
            if (nguoiDung == null)
                return Json(new { success = false, message = "Không tìm thấy thông tin người dùng!" });

            var hoTro = new HoTroKhachHang
            {
                LoaiVanDe = loaiVanDe,
                MoTa = moTa,
                MaNguoiDung = nguoiDung.MaNguoiDung,
                Ten = Ten,
                Email = Email,
                TrangThai = "Đang xử lý",
                NguoiDung = nguoiDung
            };

            _context.HoTroKhachHang.Add(hoTro);
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Gửi yêu cầu hỗ trợ thành công!" });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = $"Đã có lỗi xảy ra: {ex.Message}" });
        }
    }

}
