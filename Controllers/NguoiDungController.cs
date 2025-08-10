using Microsoft.AspNetCore.Mvc;
using TuVanTrucTuyen.Models;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using System.Text.RegularExpressions;

namespace TuVanTrucTuyen.Controllers
{
    public class NguoiDungController : Controller
    {
        private readonly AppDbContext _context;

        public NguoiDungController(AppDbContext context)
        {
            _context = context;
        }

        // Hàm tạo tài khoản Admin mặc định
        public async Task<IActionResult> TaoAdminMacDinh()
        {
            var adminEmail = "lien100219972@gmail.com";
            var existingAdmin = await _context.NguoiDung.FirstOrDefaultAsync(u => u.Email == adminEmail);

            if (existingAdmin == null)
            {
                var adminUser = new TuVanTrucTuyen.Models.NguoiDung
                {
                    Ten = "Administrator",
                    Email = adminEmail,
                    MatKhau = HashPassword("Admin@123"), // Mật khẩu mặc định
                    VaiTro = "Admin",

                    // Gán giá trị mặc định 
                    SDT = "000000000",  
                    MoTa = "Chưa có mô tả",
                    AnhDaiDien = "default.jpg",
                    VerifyKey = Guid.NewGuid().ToString("N").Substring(0, 10) // Tạo VerifyKey ngẫu nhiên
                };

                _context.NguoiDung.Add(adminUser);
                await _context.SaveChangesAsync();
                return Content("Tài khoản Admin đã được tạo!");
            }

            return Content("Admin đã tồn tại.");
        }

        [HttpGet]
        public IActionResult DangKy()
        {
            return View();
        }

        // 👉 ĐĂNG KÝ NGƯỜI DÙNG
        [HttpPost]
        public async Task<IActionResult> DangKy(string Name, string Email, string Password, string ConfirmPassword, string VerifyKey)
        {
            if (Password != ConfirmPassword)
            {
                ModelState.AddModelError("ConfirmPassword", "Mật khẩu xác nhận không trùng khớp.");
                ViewBag.Name = Name;
                ViewBag.Email = Email;
                return View();
            }

            if (!Regex.IsMatch(VerifyKey ?? "", @"^\d.{9}$"))
            {
                ModelState.AddModelError("VerifyKey", "VerifyKey phải bắt đầu bằng chữ số và có đúng 10 ký tự.");
                ViewBag.Name = Name;
                ViewBag.Email = Email;
                return View();
            }

            if (await _context.NguoiDung.AnyAsync(m => m.Email == Email))
            {
                ModelState.AddModelError("Email", "Email đã tồn tại.");
                ViewBag.Name = Name;
                return View();
            }

            var nguoidung = new TuVanTrucTuyen.Models.NguoiDung
            {
                Ten = Name,
                Email = Email,
                MatKhau = HashPassword(Password),
                VaiTro = "Người dùng",
                SDT = "000000000",
                MoTa = "Chưa có mô tả",
                AnhDaiDien = "default.jpg",
                VerifyKey = HashPassword(VerifyKey)
            };

            _context.NguoiDung.Add(nguoidung);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Đăng ký thành công! Bạn có thể đăng nhập ngay.";
            return RedirectToAction("DangNhap");
        }
        public IActionResult DangNhap()
        {
            return View();
        }
        // ĐĂNG NHẬP
        [HttpPost]
        public async Task<IActionResult> DangNhap(string email, string password)
        {
            await TaoAdminMacDinh();
            var user = await _context.NguoiDung.FirstOrDefaultAsync(m => m.Email == email);

            if (user == null)
            {
                ModelState.AddModelError("", "Email hoặc mật khẩu không chính xác.");
                return View();
            }

            int failedAttempts = HttpContext.Session.GetInt32($"FailedLogin_{email}") ?? 0;
            DateTime? lockoutEnd = HttpContext.Session.GetString($"LockoutEnd_{email}") != null
                ? DateTime.Parse(HttpContext.Session.GetString($"LockoutEnd_{email}"))
                : (DateTime?)null;

            if (lockoutEnd.HasValue && lockoutEnd > DateTime.UtcNow)
            {
                ModelState.AddModelError("", $"Tài khoản bị khóa đến {lockoutEnd.Value}.");
                return View();
            }

            if (user.MatKhau != HashPassword(password))
            {
                failedAttempts++;
                HttpContext.Session.SetInt32($"FailedLogin_{email}", failedAttempts);

                if (failedAttempts >= 3)
                {
                    lockoutEnd = DateTime.UtcNow.AddMinutes(30);
                    HttpContext.Session.SetString($"LockoutEnd_{email}", lockoutEnd.ToString());
                    ModelState.AddModelError("", "Đăng nhập sai 3 lần, tài khoản bị khóa 30 phút.");
                }
                else
                {
                    ModelState.AddModelError("", $"Sai mật khẩu ({failedAttempts}/3).");
                }

                return View();
            }

            // Xóa trạng thái thất bại khi đăng nhập thành công
            HttpContext.Session.Remove($"FailedLogin_{email}");
            HttpContext.Session.Remove($"LockoutEnd_{email}");

            // ✅ **Thiết lập Claims để xác thực**
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Ten),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.NameIdentifier, user.MaNguoiDung.ToString()),
                new Claim("Avatar", "/Image/" + (user.AnhDaiDien ?? "default.jpg")),
                new Claim(ClaimTypes.Role, user.VaiTro)
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = false // Cho phép lưu đăng nhập khi đóng trình duyệt
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties
            );
            // Trong controller sau khi đăng nhập thành công:
            HttpContext.Session.SetString("NguoiDungVaiTro", user.VaiTro);

            return RedirectToAction("Index", "Home");
        }

        //  ĐĂNG XUẤTs
        public async Task<IActionResult> DangXuat()
        {
            // Xóa xác thực người dùng
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            // Xóa Session nếu có
            HttpContext.Session.Clear();

            // Chuyển hướng về trang đăng nhập
            return RedirectToAction("DangNhap", "NguoiDung");
        }


        // 👉 HÀM BĂM MẬT KHẨU
        private string HashPassword(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(bytes);
            }
        }

        public async Task<IActionResult> TrangCaNhan()
        {
            if (!User.Identity.IsAuthenticated)
        {
            return RedirectToAction("DangNhap", "NguoiDung");
        }

        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(userId, out int maNguoiDung))
        {
            return View("Error", "Không tìm thấy người dùng");
        }

        var nguoiDung = await _context.NguoiDung
            .FirstOrDefaultAsync(u => u.MaNguoiDung == maNguoiDung);

        if (nguoiDung == null)
        {
            return View("Error", "Không tìm thấy thông tin cá nhân");
        }

        return View(nguoiDung); // Trả về view với model là người dùng
        }

        [HttpGet]
        public async Task<IActionResult> CapNhatThongTin()
        {
            if (!User.Identity.IsAuthenticated)
                return RedirectToAction("DangNhap", "NguoiDung");

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userId, out int maNguoiDung))
                return View("Error");

            var nguoiDung = await _context.NguoiDung.FirstOrDefaultAsync(u => u.MaNguoiDung == maNguoiDung);
            if (nguoiDung == null)
                return View("Error");

            return View(nguoiDung);
        }


        [HttpPost]
        public async Task<IActionResult> CapNhatThongTin(NguoiDung nguoiDung, IFormFile anhMoi, string MatKhauCu, string MatKhauMoi, string XacNhanMatKhauMoi)
        {
            if (!User.Identity.IsAuthenticated)
                return RedirectToAction("DangNhap", "NguoiDung");

            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(userId, out int maNguoiDung))
                return View("Error", "Không tìm thấy người dùng");

            var existingUser = await _context.NguoiDung.FirstOrDefaultAsync(u => u.MaNguoiDung == maNguoiDung);
            if (existingUser == null)
                return View("Error", "Không tìm thấy thông tin cá nhân");

            // ✅ Cập nhật thông tin cơ bản
            existingUser.Ten = nguoiDung.Ten;
            existingUser.SDT = nguoiDung.SDT;
            existingUser.MoTa = nguoiDung.MoTa;

            // ✅ Xử lý đổi mật khẩu (nếu có)
            if (!string.IsNullOrEmpty(MatKhauCu) && !string.IsNullOrEmpty(MatKhauMoi))
            {
                var hashedOld = HashPassword(MatKhauCu);
                if (existingUser.MatKhau != hashedOld)
                {
                    ModelState.AddModelError("", "Mật khẩu hiện tại không đúng.");
                    return View(existingUser);
                }

                if (MatKhauMoi != XacNhanMatKhauMoi)
                {
                    ModelState.AddModelError("", "Mật khẩu xác nhận không khớp.");
                    return View(existingUser);
                }

                existingUser.MatKhau = HashPassword(MatKhauMoi);
            }

            // ✅ Xử lý ảnh đại diện mới (nếu có)
            if (anhMoi != null && anhMoi.Length > 0)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Image");
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(anhMoi.FileName);
                var filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await anhMoi.CopyToAsync(stream);
                }

                existingUser.AnhDaiDien = fileName;
            }

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Cập nhật thông tin thành công!";
            return RedirectToAction("TrangCaNhan");
        }

        public IActionResult DanhSachNguoiDung2()
        {
            var nguoiDungList = _context.NguoiDung.ToList();
            return View(nguoiDungList);
        }


        [HttpPost]
        public JsonResult ThemNguoiDungAjax(IFormCollection form, IFormFile Avatar)
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            if (role != "Admin")
            {
                return Json(new { success = false, message = "Bạn không có quyền thêm người dùng!" });
            }
            try
            {
                string ten = form["Name"];
                string sdt = form["SDT"];
                string email = form["Email"];
                string password = HashPassword(form["Password"]);
                string repassword = HashPassword(form["ConfirmPassword"]);
                string moTa = form["MoTa"];
                string verifyKey = form["VerifyKey"];
                // ✅ Kiểm tra mật khẩu và mật khẩu nhập lại
                if (password != repassword)
                {
                    return Json(new { success = false, message = "Mật khẩu xác nhận không khớp!" });
                }

                // ✅ Kiểm tra email đã tồn tại chưa
                var emailExists = _context.NguoiDung.Any(u => u.Email == email);
                if (emailExists)
                {
                    return Json(new { success = false, message = "Email đã được sử dụng. Vui lòng chọn email khác!" });
                }

                if (verifyKey.Length != 10 || !char.IsDigit(verifyKey[0]))
                {
                    return Json(new { success = false, message = "VerifyKey phải có 10 ký tự và bắt đầu bằng số!" });
                }

                string avatarFileName = "default.jpg";

                if (Avatar != null && Avatar.Length > 0)
                {
                    avatarFileName = Path.GetFileName(Avatar.FileName);
                    string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Image", avatarFileName);
                    using (var stream = new FileStream(path, FileMode.Create))
                    {
                        Avatar.CopyTo(stream);
                    }
                }

                

                var newUser = new TuVanTrucTuyen.Models.NguoiDung
                {
                    Ten = ten,
                    SDT = sdt,
                    Email = email,
                    MatKhau = password,
                    MoTa = moTa,
                    VerifyKey = verifyKey,
                    VaiTro = "Người dùng",
                    AnhDaiDien = avatarFileName
                };

                _context.NguoiDung.Add(newUser);
                _context.SaveChanges();

                return Json(new { success = true, message = "Thêm người dùng thành công!" });
            }
            catch
            {
                return Json(new { success = false, message = "Đã xảy ra lỗi!" });
            }
        }

        // =================== AJAX: Xóa người dùng ===================
        [HttpPost]
        public JsonResult XoaNguoiDung(int maNguoiDung)
        {
            // var currentUser = HttpContext.Session.GetString("NguoiDung") != null 
            //     ? Newtonsoft.Json.JsonConvert.DeserializeObject<NguoiDung>(HttpContext.Session.GetString("NguoiDung")) 
            //     : null;
            // if (currentUser == null || currentUser.VaiTro != "admin")
            // {
            //     return Json(new { success = false, message = "Bạn không có quyền xóa người dùng!" });
            // }

            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            if (role != "Admin")
            {
                return Json(new { success = false, message = "Bạn không có quyền xóa người dùng!" });
            }

            var user = _context.NguoiDung.Find(maNguoiDung);
            if (user != null)
            {
                _context.NguoiDung.Remove(user);
                _context.SaveChanges();
                return Json(new { success = true });
            }
            return Json(new { success = false, message = "Không tìm thấy người dùng!" });
        }

        // =================== AJAX: Lấy chi tiết người dùng để sửa ===================
        
        [HttpGet]
        public IActionResult GetUserDetails(int userId)
        {
                var user = _context.NguoiDung.FirstOrDefault(x => x.MaNguoiDung == userId);
            if (user == null)
            {
                return NotFound();
            }

            return Json(new
            {
                user.MaNguoiDung,
                user.Ten,
                user.SDT,
                user.Email,
                user.MoTa,
                user.VaiTro,
                user.VerifyKey,
                Avatar = user.AnhDaiDien
            });
        }


        // =================== AJAX: Sửa thông tin người dùng ===================
        [HttpPost]
        public JsonResult SuaNguoiDungAjax(IFormCollection form, IFormFile Avatar)
        {
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            if (role != "Admin")
            {
                return Json(new { success = false, message = "Bạn không có quyền sửa người dùng!" });
            }
            try
            {
                int maNguoiDung = int.Parse(form["MaNguoiDung"]);
                var user = _context.NguoiDung.Find(maNguoiDung);

                if (user == null)
                    return Json(new { success = false, message = "Người dùng không tồn tại!" });

                user.Ten = form["Ten"];
                user.SDT = form["SDT"];
                user.Email = form["Email"];
                user.MoTa = form["MoTa"];
                user.VerifyKey = form["VerifyKey"];

                if (!string.IsNullOrWhiteSpace(form["Password"]))
                {
                    user.MatKhau = HashPassword(form["Password"]);
                }

                if (Avatar != null && Avatar.Length > 0)
                {
                    string fileName = Path.GetFileName(Avatar.FileName);
                    string filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/Image", fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        Avatar.CopyTo(stream);
                    }
                    user.AnhDaiDien = fileName;
                }

                _context.SaveChanges();
                return Json(new { success = true });
            }
            catch
            {
                return Json(new { success = false, message = "Cập nhật thất bại!" });
            }
        }
            
    }
}
