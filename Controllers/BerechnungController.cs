using Microsoft.AspNetCore.Mvc;
using ZSK.Data;
using ZSK.Services;

namespace ZSK.Controllers
{
    public class BerechnungController : Controller
    {
        private readonly ZSKContext _context;

        public BerechnungController(ZSKContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult EuroZuTiere()
        {
            ViewBag.Tiere = _context.Tiere.ToList();
            return View();
        }

        [HttpPost]
        public IActionResult EuroZuTiere(decimal betrag)
        {
            try
            {
                var berechnung = new Berechnung(_context);
                var ergebnis = berechnung.EuroZuTiere(betrag);

                ViewBag.Ergebnis = ergebnis;
                ViewBag.Betrag = betrag;
            }
            catch (ArgumentOutOfRangeException)
            {
                ModelState.AddModelError("betrag", "Der Betrag darf nicht negativ sein.");
                ViewBag.Betrag = betrag;
            }

            ViewBag.Tiere = _context.Tiere.ToList();
            return View();
        }

        [HttpGet]
        public IActionResult TiereZuEuro()
        {
            ViewBag.Tiere = _context.Tiere
                .OrderByDescending(t => t.WertInEuro)
                .ToList();
            return View();
        }

        [HttpPost]
        public IActionResult TiereZuEuro(Dictionary<string, int> eingabeTiere)
        {
            var berechnung = new Berechnung(_context);
            decimal total = berechnung.TiereZuEuro(eingabeTiere);

            ViewBag.Tiere = _context.Tiere
                .OrderByDescending(t => t.WertInEuro)
                .ToList();

            ViewBag.Total = total;
            ViewBag.Eingabe = eingabeTiere;

            return View();
        }
    }
}
