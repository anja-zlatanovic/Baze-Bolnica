using DataBaseAccess.Entiteti;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DataBaseAccess.DTOs
{
    public class StomatologView : MedicinskoOsobljeView
    {
        public int IDSmene { get; set; }

        
        public SmenaView? RadiNaSmeni { get; set; }

        
        public StomatoloskeStoliceView? RadiNaStolici { get; set; }

        public IList<IntervencijaView> Intervencije { get; set; }

        public IList<PacijentiAmbulantaView> PacijentiAmbulanta { get; set; }

        public StomatologView()
        {
            Intervencije = new List<IntervencijaView>();
            PacijentiAmbulanta = new List<PacijentiAmbulantaView>();
        }

        public StomatologView(Stomatolog s) : base(s)
        {
            IDSmene = s.IDSmene;
            Intervencije = DataProvider.vratiIntervencijeStomatologa(s.Jmbg);
            PacijentiAmbulanta = DataProvider.vratiPacijenteAmbulantaOdStomatologa(s.Jmbg);
            RadiNaStolici = DataProvider.GetStomatoloskaStolica(s.Jmbg);
        }

        public StomatologView(string jmbg, string ime, string prezime, string nazivBolnice, int god, int idSmene)
             : base(jmbg, ime, prezime, nazivBolnice, god)
        {
            this.IDSmene = idSmene;
        }
    }
}



