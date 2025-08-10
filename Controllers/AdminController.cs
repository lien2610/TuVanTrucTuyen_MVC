using Microsoft.EntityFrameworkCore;
using TuVanTrucTuyen.Models;
using Microsoft.AspNetCore.Mvc;



namespace TuVanTrucTuyen.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult TruyCapNhanh()
        {
            return View();
        }


        //-----NGƯỜI DÙNG-----
        public IActionResult QuanLyNguoiDung()
        {
            var nguoiDung = _context.NguoiDung.ToList();
            return View("~/Views/Admin/QLNguoiDung/QuanLyNguoiDung.cshtml", nguoiDung);
        }
        // GET: Hiển thị form thêm người dùng

        public IActionResult ThemNguoiDung()
        {
            return View("~/Views/Admin/QLNguoiDung/ThemNguoiDung.cshtml");
        }

        // POST: Lưu người dùng mới
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ThemNguoiDung(NguoiDung model)
        {
            if (!ModelState.IsValid)
            {
                _context.NguoiDung.Add(model);
                _context.SaveChanges();

                return RedirectToAction("QuanLyNguoiDung");
            }

            _context.NguoiDung.Add(model);
            _context.SaveChanges();

            return RedirectToAction("QuanLyNguoiDung"); // hoặc action quản lý danh sách người dùng
        }

        public IActionResult ChinhSuaNguoiDung(int id)
        {
            var nguoiDung = _context.NguoiDung.Find(id);
            if (nguoiDung == null)
            {
                return NotFound();
            }

            return View("~/Views/Admin/QLNguoiDung/ChinhSuaNguoiDung.cshtml", nguoiDung);

        }

        // POST: Admin/ChinhSuaNguoiDung/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ChinhSuaNguoiDung(int id, NguoiDung nguoiDung)
        {
            if (ModelState.IsValid)
            {
                _context.NguoiDung.Update(nguoiDung);
                _context.SaveChanges();
                return RedirectToAction("QuanLyNguoiDung");
            }

            _context.NguoiDung.Update(nguoiDung);
            _context.SaveChanges();
            return RedirectToAction("QuanLyNguoiDung");
        }
        public IActionResult XoaNguoiDung(int id)
        {
            var nguoiDung = _context.NguoiDung.FirstOrDefault(n => n.MaNguoiDung == id);
            if (nguoiDung == null)
            {
                return NotFound();
            }

            _context.NguoiDung.Remove(nguoiDung);
            _context.SaveChanges();

            return RedirectToAction("QuanLyNguoiDung");
        }
        [HttpPost, ActionName("XoaNguoiDung")]
        [ValidateAntiForgeryToken]
        public IActionResult XoaNguoiDungConfirmed(int id)
        {
            var nguoiDung = _context.NguoiDung.FirstOrDefault(n => n.MaNguoiDung == id);
            if (nguoiDung == null)
            {
                return NotFound();
            }

            _context.NguoiDung.Remove(nguoiDung);
            _context.SaveChanges();

            return RedirectToAction("QuanLyNguoiDung");
        }


        //-----------------------CHUYÊN GIA----------------------------------------------------
     
        public IActionResult QuanLyChuyenGia()
        {
            var chuyenGia = _context.ChuyenGia.ToList();
            return View("~/Views/Admin/QLChuyenGia/QuanLyChuyenGia.cshtml", chuyenGia);
       
        }
        public IActionResult ThemChuyenGia()
        {
            return View("~/Views/Admin/QLChuyenGia/ThemChuyenGia.cshtml");
        }

        // POST: Lưu người dùng mới
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ThemChuyenGia(ChuyenGia model)
        {
            if (!ModelState.IsValid)
            {
                _context.ChuyenGia.Add(model);
                _context.SaveChanges();

                return RedirectToAction("QuanLyChuyenGia");
            }

            _context.ChuyenGia.Add(model);
            _context.SaveChanges();

            return RedirectToAction("QuanLyChuyenGia"); // hoặc action quản lý danh sách người dùng
        }
        public IActionResult ChiTietChuyenGia(int id)
        {
            var chuyenGia = _context.ChuyenGia.FirstOrDefault(nd => nd.MaChuyenGia == id);
            if (chuyenGia == null)
            {
                return NotFound();
            }

            return View("~/Views/Admin/QLChuyenGia/QuanLyChuyenGia.cshtml", chuyenGia);
        }
        public IActionResult ChinhSuaChuyenGia(int id)
        {
            var chuyenGia = _context.ChuyenGia.FirstOrDefault(x => x.MaChuyenGia == id);
            if (chuyenGia == null)
            {
                return NotFound();
            }
            return View("~/Views/Admin/QLChuyenGia/ChinhSuaChuyenGia.cshtml", chuyenGia);
        }

        // POST: Admin/ChinhSuachuyenGia/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ChinhSuaChuyenGia(int id, ChuyenGia model)
        {
            if (id != model.MaChuyenGia)
            {
                return BadRequest();
            }
            if (!ModelState.IsValid)
            {
               
                return View("~/Views/Admin/QLChuyenGia/ChinhSuaChuyenGia.cshtml", model); // Trả về view kèm lỗi
            }
            var chuyenGia = _context.ChuyenGia.Find(id);
            if (chuyenGia == null)
            {
                return NotFound();
            }

            // Cập nhật các trường (trừ MaNguoiDung)
            chuyenGia.MaDichVu = model.MaDichVu;
            chuyenGia.KinhNghiem = model.KinhNghiem;
            chuyenGia.MoTa = model.MoTa;
            chuyenGia.PhiTuVan = model.PhiTuVan;

           
            _context.SaveChanges();
            
            return RedirectToAction("QuanLyChuyenGia");
        }
        public IActionResult XoaChuyenGia(int id)
        {
            var chuyenGia = _context.ChuyenGia.FirstOrDefault(n => n.MaChuyenGia == id);
            if (chuyenGia == null)
            {
                return NotFound();
            }

            _context.ChuyenGia.Remove(chuyenGia);
            _context.SaveChanges();

            return RedirectToAction("QuanLyChuyenGia");
        }
        [HttpPost, ActionName("XoaChuyenGia")]
        [ValidateAntiForgeryToken]
        public IActionResult XoaChuyenGiaConfirmed(int id)
        {
            var chuyenGia = _context.ChuyenGia.FirstOrDefault(n => n.MaChuyenGia == id);
            if (chuyenGia == null)
            {
                return NotFound();
            }

            _context.ChuyenGia.Remove(chuyenGia);
            _context.SaveChanges();

            return RedirectToAction("QuanLyChuyenGia");
        }

        //-----------------------DỊCH VỤ----------------------------------------------------
        public IActionResult QuanLyDichVu()
        {
            var dichVu = _context.DichVus.ToList();
            return View("~/Views/Admin/QLDichVu/QuanLyDichVu.cshtml", dichVu);
        }
        // GET: Hiển thị form thêm người dùng
        public IActionResult ThemDichVu()
        {
            return View("~/Views/Admin/QLDichVu/ThemDichVu.cshtml");
        }

        // POST: Lưu người dùng mới
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ThemDichVu(DichVu model)
        {
            if (!ModelState.IsValid)
            {
                _context.DichVus.Add(model);
                _context.SaveChanges();
                return RedirectToAction("QuanLyDichVu");
            }

            _context.DichVus.Add(model);
            _context.SaveChanges();

            Console.WriteLine("Lưu thành công");

            return RedirectToAction("QuanLyDichVu");
        }


        [HttpGet]
        public IActionResult ChinhSuaDichVu(int id)
        {
            var dichVu = _context.DichVus.Find(id);
            if (dichVu == null)
            {
                return NotFound();
            }

            return View("~/Views/Admin/QLDichVu/ChinhSuaDichVu.cshtml",dichVu);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ChinhSuaDichVu(DichVu dichVu)
        {
            if (ModelState.IsValid)
            {
                _context.DichVus.Update(dichVu);
                _context.SaveChanges();
                return RedirectToAction("QuanLyDichVu");
            }

            _context.DichVus.Update(dichVu);
            _context.SaveChanges();
            return RedirectToAction("QuanLyDichVu");
        }
        public IActionResult XoaDichVu(int id)
        {
            var dichVu = _context.DichVus.FirstOrDefault(n => n.MaDichVu == id);
            if (dichVu == null)
            {
                return NotFound();
            }

            _context.DichVus.Remove(dichVu);
            _context.SaveChanges();

            return RedirectToAction("QuanLyDichVu");
        }
        [HttpPost, ActionName("XoaDichVu")]
        [ValidateAntiForgeryToken]
        public IActionResult XoaDichVuConfirmed(int id)
        {
            var dichVu = _context.DichVus.FirstOrDefault(n => n.MaDichVu == id);
            if (dichVu == null)
            {
                return NotFound();
            }

            _context.DichVus.Remove(dichVu);
            _context.SaveChanges();

            return RedirectToAction("QuanLyDichVu");
        }

        public IActionResult HoTroKhachHang()
        {
            return View();
        }

        public IActionResult DangXuat()
        {
            // Tùy bạn xử lý logout như thế nào, tạm thời chuyển về Home
            return RedirectToAction("TrangCaNhan", "NguoiDung");
        }
    }
}
