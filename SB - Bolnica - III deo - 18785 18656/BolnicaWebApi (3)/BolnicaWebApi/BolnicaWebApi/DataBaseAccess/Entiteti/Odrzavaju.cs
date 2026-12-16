using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBaseAccess.Entiteti
{
    public class Odrzavaju
    {
        public virtual string SifraOdeljenja { get; set; }

        public virtual string JmbgHigijenicara { get; set; }

        public virtual Odeljenje Odeljenje { get; set; }

        public virtual Higijenicar Higijenicar { get; set; }

        public Odrzavaju() { }
    }
}
