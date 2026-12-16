using DataBaseAccess.Entiteti;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DataBaseAccess.DTOs
{
    public class PacijentiAmbulantaView : PacijentiView
    {
        public  string Adresa { get; set; }

        public  string JMBGStomatologa { get; set; }

        public  StomatologView? Stomatolog { get; set; }

        public PacijentiAmbulantaView()
        {

        }

        public PacijentiAmbulantaView(PacijentAmbulanta p) :base(p)
        {
            Adresa = p.Adresa;
            JMBGStomatologa = p.JMBGStomatologa;
            
           Stomatolog = DataProvider.GetStomatolog(p.JMBGStomatologa);
            
        }

    }
}
