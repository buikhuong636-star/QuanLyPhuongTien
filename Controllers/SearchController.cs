using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyPhuongTien_CK.Data;

namespace QuanLyPhuongTien_CK.Controllers
{
    [AllowAnonymous]
    public class SearchController : Controller
    {
        private readonly ApplicationDbContext _context;

        public SearchController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Search
        public async Task<IActionResult> Index(string? bienSo)
        {
            ViewData["SearchQuery"] = bienSo;

            if (string.IsNullOrEmpty(bienSo))
            {
                return View();
            }

            var query = bienSo.ToUpper().Trim();
            var results = await _context.Vehicles
                .Include(v => v.VehicleType)
                .Where(v => v.BienSoXe == query)
                .ToListAsync();

            ViewData["HasSearched"] = true;
            return View(results);
        }
    }
}
