using DataBaseAccess.Entiteti;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DataBaseAccess.DTOs
{
    public class OdeljenjeView
    {
        public string  Sifra { get; set; }

        public string  Tip { get; set; }

        public DateTime DatumIzgradnje { get; set; }

        public  string JmbgHigijenicar { get; set; }

        public  string JmbgSpecijalista { get; set; }

        public  string NazivBolnice { get; set; }

        
        public  HigijenicarView? Higijenicar { get; set; }

       
        public  BolnicaView? PripadaBolnici { get; set; }

        public  IList<PacijentiStacionariView>? PacijentiStacionari { get; set; }
        public  LekarSpecijalistaView? ImaLekare { get; set; }

        public OdeljenjeView()
        {
            PacijentiStacionari = new List<PacijentiStacionariView>();
        }

        public OdeljenjeView(Odeljenje o)
        {
            Sifra = o.Sifra;
            Tip = o.Tip;
            DatumIzgradnje = o.DatumIzgradnje;
            Higijenicar = DataProvider.VratiHigijenicara(o.JmbgHigijenicar);
            ImaLekare = DataProvider.VratiLekaraSpecijalistu(o.JmbgSpecijalista);
            PacijentiStacionari = DataProvider.vratiPacijenteStacionareIzOdeljenja(o.Sifra);
            NazivBolnice = o.NazivBolnice;
        }

        public OdeljenjeView(string sifra, string tip, DateTime datumIzgradnje, string nazivBolnice,string jmbgHigijenicara, string jmbgSpecijaliste)
        {
            Sifra = sifra;
            Tip = tip;
            DatumIzgradnje = datumIzgradnje;
            NazivBolnice = nazivBolnice;
            JmbgHigijenicar = jmbgHigijenicara;
            JmbgSpecijalista = jmbgSpecijaliste;
        }



    }
}

/*
 using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBaseAccess.Entiteti
{
    public class Odeljenje
    {
        public virtual string Sifra { get; set; }

        public virtual string Tip {  get; set; }

        public virtual DateTime DatumIzgradnje {  get; set; }

        public virtual string JmbgHigijenicar {  get; set; }

        public virtual string JmbgSpecijalista {  get; set; }

        public virtual string NazivBolnice {  get; set; }


        public virtual Higijenicar Higijenicar { get; set; }


        public virtual Bolnica PripadaBolnici { get; set; }

        public virtual IList<Odrzavaju> OdeljenjeOdrzavaju { get; set; }

        public virtual IList<PacijentStacionar> PacijentiStacionari { get; set; }
        public virtual LekarSpecijalista ImaLekare { get; set; }

        public Odeljenje() 
        {
            PacijentiStacionari = new List<PacijentStacionar>();
            OdeljenjeOdrzavaju = new List<Odrzavaju>();
        }
    }
}

 
 */