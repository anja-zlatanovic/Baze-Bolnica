using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBaseAccess.Entiteti
{
    public class PacijentAmbulanta : Pacijenti
    {
        public virtual string Adresa { get; set; }

        public virtual string JMBGStomatologa { get; set; }

        public virtual Stomatolog Stomatolog { get; set; }

        public PacijentAmbulanta() { }
    }
}
