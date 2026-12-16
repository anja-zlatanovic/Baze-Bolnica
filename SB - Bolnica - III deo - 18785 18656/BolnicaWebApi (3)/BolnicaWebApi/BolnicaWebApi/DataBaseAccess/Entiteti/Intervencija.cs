using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBaseAccess.Entiteti
{
    public class Intervencija
    {
        public virtual int ID { get; set; }

        public virtual DateTime DatumIntervencije { get; set; }

        public virtual string VrstaIntervencije { get; set; }

        public virtual string? JmbgStomatologa {  get; set; }

        public virtual Stomatolog? Stomatolog { get; set; }

        public Intervencija()
        {

        }
    }
}
