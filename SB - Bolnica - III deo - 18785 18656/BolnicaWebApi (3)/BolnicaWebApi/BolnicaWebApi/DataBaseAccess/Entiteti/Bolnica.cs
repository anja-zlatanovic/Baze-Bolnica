using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace DataBaseAccess.Entiteti
{
    public class Bolnica
    {
        public virtual string Naziv {  get; set; }

        public virtual IList<Odeljenje> Odeljenja { get; set; }

        public virtual IList<Osoblje> Osoblja { get; set; }

        public virtual IList<Pacijenti> Pacijent { get; set; }
        public Bolnica() 
        {
            Odeljenja = new List<Odeljenje>();
            Osoblja = new List<Osoblje>();
            Pacijent = new List<Pacijenti>();
        }

    }
}
