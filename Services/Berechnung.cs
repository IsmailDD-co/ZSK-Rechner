using System;
using System.Collections.Generic;
using System.Linq;
using ZSK.Data;
using ZSK.Models;

namespace ZSK.Services
{
    public class Berechnung
    {
        private readonly ZSKContext _context;

        public Berechnung(ZSKContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public Dictionary<string, int> EuroZuTiere(decimal betrag)
        {
            if (betrag >= 0)
            {

                var result = new Dictionary<string, int>();

                var tiere = _context.Tiere
                    .OrderByDescending(t => t.WertInEuro)
                    .ToList();

                foreach (var tier in tiere)
                {
                    if (tier.WertInEuro <= 0)
                        continue;

                    int anzahl = (int)(betrag / tier.WertInEuro);
                    if (anzahl > 0)
                    {
                        result[tier.Name] = anzahl;
                        betrag -= anzahl * tier.WertInEuro;
                    }
                }

                result["Restbetrag (€)"] = (int)betrag;

                return result;
            }
            else
            {

                throw new ArgumentOutOfRangeException(nameof(betrag), "Der Betrag darf nicht negativ sein.");
            }
        }
        public decimal TiereZuEuro(Dictionary<string, int> eingabeTiere)
        {
            decimal total = 0;

            var tiere = _context.Tiere.ToList();

            foreach (var item in eingabeTiere)
            {
                var tier = tiere.FirstOrDefault(t => t.Name == item.Key);
                if (tier != null)
                {
                    total += tier.WertInEuro * item.Value;
                }
            }

            return total;
        }

    }
}
