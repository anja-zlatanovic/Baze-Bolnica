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
