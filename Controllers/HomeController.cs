using Microsoft.AspNetCore.Mvc;
using ZSK.Data;
using Microsoft.EntityFrameworkCore;

namespace ZSK.Controllers
{
    public class HomeController : Controller
    {
        private readonly ZSKContext _context;

        public HomeController(ZSKContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var tiere = await _context.Tiere
                .OrderByDescending(t => t.WertInEuro)
                .ToListAsync();

            return View(tiere);
        }
    }
}
