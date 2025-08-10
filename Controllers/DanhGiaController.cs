using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Security.Claims;
using TuVanTrucTuyen.Models;

public class DanhGiaController : Controller
{
    private readonly AppDbContext _context;

    public DanhGiaController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Index(int id)
    {
        var danhGias = _context.DanhGia
            .Include(dg => dg.TuVan)
                .ThenInclude(tv => tv.ChuyenGia)
                    .ThenInclude(cg => cg.NguoiDung)
            .Include(dg => dg.TuVan)
                .ThenInclude(tv => tv.NguoiDung)
            .Where(dg => dg.TuVan != null && dg.TuVan.ChuyenGia.MaChuyenGia == id)
            .ToList();

        var chuyenGia = danhGias.FirstOrDefault()?.TuVan?.ChuyenGia
            ?? _context.ChuyenGia
                .Include(cg => cg.NguoiDung)
                .FirstOrDefault(cg => cg.MaChuyenGia == id);

        // Kiểm tra xem người dùng hiện tại đã đánh giá chuyên gia này chưa
        int maNguoiDung = GetCurrentUserId();
        bool daDanhGia = false;
        if (maNguoiDung != 0) // Đảm bảo người dùng đã đăng nhập
        {
            daDanhGia = danhGias.Any(dg => dg.TuVan != null && dg.TuVan.MaNguoiDung == maNguoiDung);
        }

        ViewBag.ChuyenGia = chuyenGia;
        ViewBag.DaDanhGia = daDanhGia;

        return View(danhGias);
    }

    [HttpPost]
    public IActionResult Create(int soSao, string binhLuan)
    {
        try
        {
            if (soSao < 1 || soSao > 5)
            {
                return Json(new { success = false, message = "Số sao phải từ 1 đến 5." });
            }

            int maNguoiDung = GetCurrentUserId();
            if (maNguoiDung == 0)
            {
                return Json(new { success = false, message = "Người dùng chưa đăng nhập." });
            }

            var tuVanMoiNhat = _context.TuVan
                .Where(tv => tv.MaNguoiDung == maNguoiDung)
                .OrderByDescending(tv => tv.ThoiGianBatDau)
                .FirstOrDefault();

            if (tuVanMoiNhat == null)
            {
                return Json(new { success = false, message = "Không tìm thấy tư vấn nào." });
            }

            var daDanhGia = _context.DanhGia.Any(dg => dg.MaTuVan == tuVanMoiNhat.MaTuVan && dg.TuVan.MaNguoiDung == maNguoiDung);
            if (daDanhGia)
            {
                return Json(new { success = false, message = "Bạn đã đánh giá tư vấn này." });
            }

            var danhGia = new DanhGia
            {
                MaTuVan = tuVanMoiNhat.MaTuVan,
                SoSao = soSao,
                BinhLuan = binhLuan ?? "",
                NgayDanhGia = DateTime.Now
            };

            _context.DanhGia.Add(danhGia);
            _context.SaveChanges();

            return Json(new { success = true, message = "Đánh giá đã được lưu thành công!" });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Lỗi khi lưu đánh giá: " + ex.Message });
        }
    }

    private int GetCurrentUserId()
    {
        var userEmail = User.FindFirst(ClaimTypes.Email)?.Value; // Lấy email người dùng đang đăng nhập
        if (string.IsNullOrEmpty(userEmail))
        {
            return 0; // Chưa đăng nhập
        }

        var user = _context.NguoiDung.FirstOrDefault(nd => nd.Email == userEmail);
        return user?.MaNguoiDung ?? 0;
    }
}
