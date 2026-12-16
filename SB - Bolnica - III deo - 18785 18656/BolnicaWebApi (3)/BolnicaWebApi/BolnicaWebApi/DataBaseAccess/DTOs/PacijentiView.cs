using DataBaseAccess.Entiteti;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DataBaseAccess.DTOs
{
    public class PacijentiView
    {
        public  string Jmbg { get; set; }

        public  string Ime { get; set; }

        public  string Prezime { get; set; }

        public  string NazivBolnice { get; set; }

        public  string JmbgLekarOpstePrakse { get; set; }

        public  LekarOpstePrakseView? LekarOpstePrakse { get; set; }

        public  BolnicaView? PacijentUBolnici { get; set; }

        public PacijentiView()
        {

        }

        public PacijentiView(Pacijenti p)
        {
            Jmbg = p.Jmbg;
            Ime = p.Ime;
            Prezime = p.Prezime;
            NazivBolnice = p.NazivBolnice;
            JmbgLekarOpstePrakse = p.JmbgLekarOpstePrakse;

            if (p.LekarOpstePrakse != null)
            {
                LekarOpstePrakse = DataProvider.GetLekarOpstePrakse(p.LekarOpstePrakse.Jmbg);
            }

            if (p.PacijentUBolnici != null)
            {
                PacijentUBolnici = new BolnicaView();
            }
        }


    }
}
