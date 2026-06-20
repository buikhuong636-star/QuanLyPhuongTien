using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuanLyPhuongTien_CK.Data;
using QuanLyPhuongTien_CK.Models;

namespace QuanLyPhuongTien_CK.Controllers
{
    [Authorize(Roles = "User")]
    public class ReflectController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReflectController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Reflect
        public IActionResult Index()
        {
            ViewBag.VehicleTypeId = new SelectList(_context.VehicleTypes, "Id", "Name");
            return View();
        }

        // POST: Reflect
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index([Bind("BienSoXe,ThoiGianViPham,NoiDung,VehicleTypeId")] Vehicle vehicle, IFormFile? imageFile)
        {
            if (!string.IsNullOrEmpty(vehicle.BienSoXe))
            {
                vehicle.BienSoXe = vehicle.BienSoXe.ToUpper().Trim();
            }

            // Gán các giá trị mặc định theo yêu cầu
            vehicle.TrangThai = false; // Mặc định là chưa xử lý

            // Xử lý upload ảnh minh chứng
            if (imageFile == null || imageFile.Length == 0)
            {
                ModelState.AddModelError("HinhAnh", "Vui lòng upload hình ảnh minh chứng vi phạm.");
            }
            else
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }
                var uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(imageFile.FileName);
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);
                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(fileStream);
                }
                vehicle.HinhAnh = "/uploads/" + uniqueFileName;
            }

            ModelState.Clear();
            TryValidateModel(vehicle);

            if (ModelState.IsValid)
            {
                _context.Add(vehicle);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Gửi phản ánh vi phạm thành công! Phản ánh của bạn đang được chờ quản trị viên phê duyệt.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.VehicleTypeId = new SelectList(_context.VehicleTypes, "Id", "Name", vehicle.VehicleTypeId);
            return View(vehicle);
        }
    }
}
