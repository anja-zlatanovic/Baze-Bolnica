using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBaseAccess.Entiteti
{
    public class LekarSpecijalista:MedicinskoOsoblje
    {
        public virtual string Specijalnost { get; set; }

        public virtual IList<Odeljenje> ZaduzenZaOdeljenja { get; set; }

        public virtual IList<PacijentStacionar> PratiPacijenteStacionare { get; set; }

        public LekarSpecijalista()
        {
            ZaduzenZaOdeljenja = new List<Odeljenje>();
            PratiPacijenteStacionare = new List<PacijentStacionar>();
        }
    }
}
