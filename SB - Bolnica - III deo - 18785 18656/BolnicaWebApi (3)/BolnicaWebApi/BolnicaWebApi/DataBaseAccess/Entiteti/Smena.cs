using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBaseAccess.Entiteti
{
    public class Smena
    {
        public virtual int  ID { get; set; }

        public virtual string TipSmene { get; set; }

        public virtual IList<Stomatolog> StomatoloziIzSmene { get; set; }
        public Smena() 
        {
            StomatoloziIzSmene = new List<Stomatolog>();
        }
    }
}
