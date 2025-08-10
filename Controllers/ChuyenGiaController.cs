using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TuVanTrucTuyen.Models;
using System.Linq;
using System.Threading.Tasks;
using System.Security.Claims;

namespace TuVanTrucTuyen.Controllers
{
    public class ChuyenGiaController : Controller
    {
        private readonly AppDbContext _context;

        public ChuyenGiaController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Login()
        {
            return View();
        }
        // GET: Hiển thị form đặt lịch
        public async Task<IActionResult> DatLich(int id)
        {
            var chuyenGia = await _context.ChuyenGia
                .Include(c => c.NguoiDung)
                .Include(c => c.DichVu)
                .FirstOrDefaultAsync(c => c.MaChuyenGia == id);

            if (chuyenGia == null)
            {
                return NotFound();
            }

            return View(chuyenGia);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DatLich(int id, DateTime ThoiGianBatDau, DateTime ThoiGianKetThuc, string GhiChu = "")
        {
            // Kiểm tra người dùng đã đăng nhập chưa
            if (!User.Identity.IsAuthenticated)
            {
                TempData["ErrorMessage"] = "Bạn cần đăng nhập để đặt lịch tư vấn.";
                return RedirectToAction("DangNhap", "NguoiDung"); // Chuyển hướng đến trang đăng nhập
            }

            // Lấy userId từ Claims
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            {
                TempData["ErrorMessage"] = "Lỗi xác thực người dùng. Vui lòng đăng nhập lại.";
                return RedirectToAction("DangNhap", "NguoiDung");
            }

            // Lấy thông tin chuyên gia
            var chuyenGia = await _context.ChuyenGia.FindAsync(id);
            if (chuyenGia == null)
            {
                return NotFound();
            }

            // Kiểm tra thời gian hợp lệ
            if (ThoiGianBatDau >= ThoiGianKetThuc)
            {
                TempData["ErrorMessage"] = "Thời gian kết thúc phải sau thời gian bắt đầu.";
                return RedirectToAction("DatLich", new { id });
            }

            // Kiểm tra lịch trùng
            var lichTrung = await _context.TuVan
                .AnyAsync(t => t.MaChuyenGia == id &&
                              t.ThoiGianBatDau < ThoiGianKetThuc &&
                              t.ThoiGianKetThuc > ThoiGianBatDau &&
                              t.TrangThai != "Đã hủy");

            if (lichTrung)
            {
                TempData["ErrorMessage"] = "Chuyên gia đã có lịch trong khoảng thời gian này.";
                return RedirectToAction("DatLich", new { id });
            }

            // Tạo lịch hẹn mới
            var tuVan = new TuVan
            {
                MaChuyenGia = id,
                MaNguoiDung = userId,
                TrangThai = "Chờ Xác Nhận ",
                ThoiGianBatDau = ThoiGianBatDau,
                ThoiGianKetThuc = ThoiGianKetThuc,
            };

            // Lưu vào bảng TuVan
            _context.TuVan.Add(tuVan);
            await _context.SaveChangesAsync();

            // Hiển thị thông báo thành công
            TempData["SuccessMessage"] = "Đặt lịch tư vấn thành công! Chúng tôi sẽ liên hệ với bạn sớm.";

            return RedirectToAction("DatLich", new { id });
        }

        public async Task<IActionResult> Index(string searchString, int? maDichVu)
        {
            var chuyenGias = _context.ChuyenGia
                .Include(cg => cg.NguoiDung)
                .Include(cg => cg.DichVu)
                .AsQueryable();

            // Tìm kiếm theo tên hoặc mã chuyên gia
            if (!string.IsNullOrEmpty(searchString))
            {
                if (int.TryParse(searchString, out int maChuyenGia))
                {
                    chuyenGias = chuyenGias.Where(cg => cg.MaChuyenGia == maChuyenGia);
                }
                else
                {
                    chuyenGias = chuyenGias.Where(cg => cg.NguoiDung.Ten.Contains(searchString));
                }
            }

            // Lọc theo dịch vụ nếu có
            if (maDichVu.HasValue)
            {
                chuyenGias = chuyenGias.Where(cg => cg.MaDichVu == maDichVu);
            }

            ViewBag.DichVus = await _context.DichVus.ToListAsync();
            ViewBag.SelectedDichVu = maDichVu;

            return View(await chuyenGias.ToListAsync());
        }
        public async Task<IActionResult> ChiTietChuyenGia(int id)
        {
            // Lấy thông tin chuyên gia
            var chuyenGia = await _context.ChuyenGia
                .Include(cg => cg.NguoiDung)
                .Include(cg => cg.DichVu)
                .FirstOrDefaultAsync(cg => cg.MaChuyenGia == id);

            if (chuyenGia == null)
            {
                return NotFound();
            }

            // Lấy danh sách đánh giá
            var danhGias = await _context.DanhGia
                .Where(d => d.TuVan.MaChuyenGia == id)
                .Include(d => d.TuVan)
                    .ThenInclude(tv => tv.NguoiDung)
                .OrderByDescending(d => d.NgayDanhGia)
                .ToListAsync();

            // Tính điểm trung bình và số lượng đánh giá
            double averageRating = danhGias.Any() ? danhGias.Average(d => d.SoSao) : 0;
            int reviewCount = danhGias.Count;

            // Gán dữ liệu vào ViewBag
            ViewBag.AverageRating = Math.Round(averageRating, 1);
            ViewBag.ReviewCount = reviewCount;
            ViewBag.DanhGias = danhGias; // Truyền danh sách DanhGia đầy đủ

            return View(chuyenGia);
        }

        [HttpPost]
        public async Task<IActionResult> LuuDanhGia(int maChuyenGia, int soSao, string binhLuan)
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login", "Account");
            }

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            var tuVan = await _context.TuVan
                .FirstOrDefaultAsync(tv => tv.MaNguoiDung == userId && tv.MaChuyenGia == maChuyenGia && tv.TrangThai == "Hoàn thành");

            if (tuVan == null)
            {
                TempData["ErrorMessage"] = "Bạn chỉ có thể đánh giá khi đã hoàn thành tư vấn.";
                return RedirectToAction("ChiTietChuyenGia", new { id = maChuyenGia });
            }

            var danhGia = new DanhGia
            {
                MaTuVan = tuVan.MaTuVan,
                SoSao = soSao,
                BinhLuan = binhLuan,
                NgayDanhGia = DateTime.Now
            };

            _context.DanhGia.Add(danhGia);
            await _context.SaveChangesAsync();

            return RedirectToAction("ChiTietChuyenGia", new { id = maChuyenGia });
        }
 


    }
}