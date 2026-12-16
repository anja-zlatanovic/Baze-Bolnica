using DataBaseAccess.Entiteti;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DataBaseAccess.DTOs
{
    public class OsobljeView
    {
        public string Jmbg {  get; set; }
        public string  Ime { get; set; }

        public string  Prezime { get; set; }

        public string  NazivBolnice { get; set; }
        
        public BolnicaView? RadiUBolnici { get; set; }

        public OsobljeView() { }

        public OsobljeView(Osoblje osoblje)
        {
            Jmbg = osoblje.Jmbg;
            Ime = osoblje.Ime;
            Prezime = osoblje.Prezime;
            NazivBolnice = osoblje.NazivBolnice;
        }

        public OsobljeView(string jmbg, string ime, string prezime, string nazivBolnice)
        {
            Jmbg = jmbg;
            Ime = ime;
            Prezime = prezime;
            NazivBolnice = nazivBolnice;
        }

    }
}
