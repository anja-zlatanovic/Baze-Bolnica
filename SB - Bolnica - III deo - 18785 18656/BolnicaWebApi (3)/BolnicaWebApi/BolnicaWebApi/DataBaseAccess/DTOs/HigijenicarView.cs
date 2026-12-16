using DataBaseAccess.Entiteti;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DataBaseAccess.DTOs
{
    public class HigijenicarView : NemedicinskoOsobljeView
    {
        public string SifraOdeljenja { get; set; }

        
        public OdeljenjeView? Odeljenje { get; set; }

        public HigijenicarView() { }

        public HigijenicarView(Higijenicar h) : base(h)
        {
            SifraOdeljenja = h.SifraOdeljenja;
            Odeljenje = DataProvider.GetOdeljenje(h.SifraOdeljenja);
            
        }
    }
}