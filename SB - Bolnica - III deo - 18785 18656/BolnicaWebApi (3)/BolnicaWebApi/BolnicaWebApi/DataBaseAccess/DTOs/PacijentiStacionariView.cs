using DataBaseAccess.Entiteti;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DataBaseAccess.DTOs
{
    public class PacijentiStacionariView : PacijentiView
    {
        public  DateTime DatumPrijema { get; set; }

        public  DateTime DatumOtpusta { get; set; }

        public  string SifraOdeljenja { get; set; }
  
        public  string JMBGLekaraSpecijaliste { get; set; }
        
       
        public  OdeljenjeView? NalaziSeUOdeljenju { get; set; }
        
        
        public  LekarSpecijalistaView? LekariSpecijalisti { get; set; }

        public PacijentiStacionariView()
        {

        }

        public PacijentiStacionariView(PacijentStacionar p) :base(p)
        {
            DatumPrijema = p.DatumPrijema;
            DatumOtpusta = p.DatumOtpusta;
            SifraOdeljenja = p.SifraOdeljenja;
            JMBGLekaraSpecijaliste = p.JMBGLekaraSpecijaliste;

            NalaziSeUOdeljenju = DataProvider.GetOdeljenje(p.SifraOdeljenja);

            LekariSpecijalisti = DataProvider.GetLekarSpecijalista(p.JMBGLekaraSpecijaliste);
            

        }

        public PacijentiStacionariView(string jmbg, string ime, string prezime, DateTime datumPrijema, DateTime datumOtpusta, string sifraOdeljenja,string jmbgLekarOP ,string jmbgLekSpec)
        {
            Jmbg = jmbg;
            Ime = ime;
            Prezime = prezime;
            DatumPrijema = datumPrijema;
            DatumOtpusta = datumOtpusta;
            NalaziSeUOdeljenju = DataProvider.GetOdeljenje(sifraOdeljenja);
            LekarOpstePrakse = DataProvider.GetLekarOpstePrakse(jmbgLekarOP);
            JMBGLekaraSpecijaliste = jmbgLekSpec;
        }



    }
}
