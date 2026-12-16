using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBaseAccess.Entiteti
{
    public class Pacijenti
    {
        public virtual string Jmbg { get; set; }

        public virtual string Ime { get; set; }

        public virtual string Prezime { get; set; }

        public virtual string NazivBolnice { get; set; }

        public virtual string JmbgLekarOpstePrakse {  get; set; }

        public virtual LekarOpstePrakse LekarOpstePrakse { get; set; }

        public virtual Bolnica PacijentUBolnici { get; set; }

        public Pacijenti() 
        {
        }
    }
}
