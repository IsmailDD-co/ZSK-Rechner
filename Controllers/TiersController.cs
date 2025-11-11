using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ZSK.Data;
using ZSK.Models;

namespace ZSK.Controllers
{
    public class TiersController : Controller
    {
    
        private const int GESCHUETZTE_ID_START = 1;
      private const int GESCHUETZTE_ID_ENDE = 4;

   private readonly ZSKContext _context;
        private readonly IConfiguration _config;


        public TiersController(ZSKContext context, IConfiguration config)
        {
    _context = context;
          _config = config;
      }

 
 [HttpGet]
        public async Task<IActionResult> Index()
  {
            var tiere = await _context.Tiere
      .OrderBy(t => t.TierId < 5 ? false : true)
      .ThenByDescending(t =>t.WertInEuro ) 
       .ToListAsync();

     

   return View(tiere);
    }


    [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddNeueTiere(List<Tier> neueTiere)
        {
            if (neueTiere == null || !neueTiere.Any())
            {
      TempData["ErrorMessage"] = "Keine gültigen Tiere zum Hinzufügen!";
     return RedirectToAction(nameof(Index));
     }

 foreach (var tier in neueTiere)
         {
        if (!string.IsNullOrWhiteSpace(tier.Name) && tier.WertInEuro > 0)
     {
         _context.Tiere.Add(tier);
       }
            }

         await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Tiere erfolgreich hinzugefügt!";

    return RedirectToAction(nameof(Index));
   }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditTier(int id, string name, decimal wert, string passkey)
        {
     
            var tier = await _context.Tiere.FindAsync(id);
         if (tier == null)
      {
            TempData["ErrorMessage"] = "Tier nicht gefunden!";
    return RedirectToAction(nameof(Index));
          }

    
     if (IstGeschuetzteTierId(id))
            {
    
         if (!IstPasskeyKorrekt(passkey))
           {
             TempData["ErrorMessage"] = "Falscher Passkey! Geschützte Tiere (ID 1-4) können nur mit Passkey bearbeitet werden.";
          return RedirectToAction(nameof(Index));
 }
          }

        
            tier.Name = name;
            tier.WertInEuro = wert;
   await _context.SaveChangesAsync();

     TempData["SuccessMessage"] = $"'{name}' erfolgreich bearbeitet!";
            return RedirectToAction(nameof(Index));
  }

   
   [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteTier(int id, string passkey)
        {

            var tier = await _context.Tiere.FindAsync(id);
            if (tier == null)
     {
    TempData["ErrorMessage"] = "Tier nicht gefunden!";
      return RedirectToAction(nameof(Index));
            }

   
            if (IstGeschuetzteTierId(id))
    {

        if (!IstPasskeyKorrekt(passkey))
                {
           TempData["ErrorMessage"] = "Falscher Passkey! Geschützte Tiere (ID 1-4) können nur mit Passkey gelöscht werden.";
        return RedirectToAction(nameof(Index));
            }
     }

     
         var tierName = tier.Name;
   _context.Tiere.Remove(tier);
    await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"'{tierName}' erfolgreich gelöscht!";
     return RedirectToAction(nameof(Index));
      }

        #region Private Helper-Methoden

        private bool IstGeschuetzteTierId(int tierId)
 {
            return tierId >= GESCHUETZTE_ID_START && tierId <= GESCHUETZTE_ID_ENDE;
    }

    
        private bool IstPasskeyKorrekt(string passkey)
 {
            if (string.IsNullOrWhiteSpace(passkey))
            {
       return false;
   }

   string? korrekterPasskey = _config["TierPasskey"];
            if (string.IsNullOrEmpty(korrekterPasskey))
  {
  return false;
      }

            return passkey == korrekterPasskey;
        }

        #endregion
}
}
