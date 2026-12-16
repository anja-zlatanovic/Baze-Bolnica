using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBaseAccess.Entiteti
{
    public class Higijenicar:NemedicinskoOsoblje
    {
        public virtual string SifraOdeljenja { get; set; }

        public virtual Odeljenje Odeljenje { get; set; }

        public virtual IList<Odrzavaju> HigijenicariOdrzavaju { get; set; }

        public Higijenicar()
        {
            HigijenicariOdrzavaju = new List<Odrzavaju>();
        }
    }
}
