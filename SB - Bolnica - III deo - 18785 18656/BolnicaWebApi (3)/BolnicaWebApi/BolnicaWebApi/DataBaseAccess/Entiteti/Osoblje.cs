using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBaseAccess.Entiteti
{
    public class Osoblje
    {
        public virtual string Jmbg {  get; set; }

        public virtual string Ime { get; set; }

        public virtual string Prezime { get; set; }

        public virtual string NazivBolnice { get; set; }

        public virtual Bolnica RadiUBolnici { get; set; }
        public Osoblje() 
        {
        }

    }
}
