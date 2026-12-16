using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DataBaseAccess.Entiteti
{
    public class Stomatolog : MedicinskoOsoblje
    {
        public virtual int IDSmene { get; set; }

        public virtual Smena RadiNaSmeni { get; set; }

        public virtual StomatoloskaStolica RadiNaStomStolici { get; set; }

        public virtual IList<Intervencija> Intervencije { get; set; }

        public virtual IList<PacijentAmbulanta> PacijentiAmbulanta { get; set; }

        public Stomatolog()
        {
            
            Intervencije = new List<Intervencija>();
            PacijentiAmbulanta = new List<PacijentAmbulanta>();
        }
    }
}
