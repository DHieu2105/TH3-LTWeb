using Microsoft.AspNetCore.Mvc;
using TH3.Models;

namespace TH3.Controllers
{
    public class PhongController : Controller
    {
        private readonly QlkhachSan2Context _context;

        public PhongController(QlkhachSan2Context context)
        {
            _context = context;
        }

        // GET: Phong
        public IActionResult Index(string loaiPhong)
        {
            IEnumerable<Phong> phongs;

            if (!string.IsNullOrEmpty(loaiPhong))
            {
                phongs = _context.Phongs.Where(p => p.MaLp == loaiPhong).ToList();
                ViewBag.LoaiPhongSelected = _context.Loaiphongs.FirstOrDefault(l => l.MaLp == loaiPhong)?.Kieuphong;
            }
            else
            {
                phongs = _context.Phongs.ToList();
                ViewBag.LoaiPhongSelected = "Tất cả phòng";
            }

            return View(phongs);
        }

        // GET: Phong/Details/5
        public IActionResult Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var phong = _context.Phongs.FirstOrDefault(p => p.Maphong == id);
            if (phong == null)
            {
                return NotFound();
            }

            return View(phong);
        }

        // API: Get Phong by Loại (AJAX)
        [HttpGet]
        public IActionResult GetPhongByLoai(string maLp)
        {
            var loaiPhong = _context.Loaiphongs.FirstOrDefault(l => l.MaLp == maLp);
            if (loaiPhong == null)
            {
                return NotFound();
            }

            var phongs = _context.Phongs
                .Where(p => p.MaLp == maLp)
                .Select(p => new
                {
                    p.Maphong,
                    p.AnhDaiDien,
                    p.TinhTrang,
                    KieuPhong = loaiPhong.Kieuphong,
                    DienTich = loaiPhong.Dientich,
                    Gia = loaiPhong.Dongiaphong
                })
                .ToList();

            return Json(new { success = true, data = phongs, kieuPhong = loaiPhong.Kieuphong });
        }
    }
}
