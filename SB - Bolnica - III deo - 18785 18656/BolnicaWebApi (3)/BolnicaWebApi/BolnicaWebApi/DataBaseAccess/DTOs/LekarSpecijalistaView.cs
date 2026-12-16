using DataBaseAccess.Entiteti;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBaseAccess.DTOs
{
    public class LekarSpecijalistaView : MedicinskoOsobljeView
    {
        public string  Specijalnost { get; set; }

        public IList<OdeljenjeView>? ZaduzenZaOdeljenja { get; set; }

        public IList<PacijentiStacionariView>? PratiPacijenteStacionare { get; set; }

        public LekarSpecijalistaView()
        {
            ZaduzenZaOdeljenja = new List<OdeljenjeView>();
            PratiPacijenteStacionare = new List<PacijentiStacionariView>();
        }

        public LekarSpecijalistaView(LekarSpecijalista lekar) :base(lekar)
        {
            Specijalnost = lekar.Specijalnost;
           
            ZaduzenZaOdeljenja = DataProvider.GetSvaOdeljenjaLekaraSpecijaliste(lekar.Jmbg);
            
            PratiPacijenteStacionare = DataProvider.GetSvePacijenteLekaraSpecijaliste(lekar.Jmbg);

            
        }
    }
}

