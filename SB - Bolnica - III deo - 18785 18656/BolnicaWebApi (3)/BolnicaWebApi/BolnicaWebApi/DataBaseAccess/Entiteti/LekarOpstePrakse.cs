using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBaseAccess.Entiteti
{
    public class LekarOpstePrakse:MedicinskoOsoblje
    {
        public virtual int BrojOrdinacije { get; set; }

        public virtual IList<Pacijenti> JeDodeljenPacijentima { get; set; }

        public LekarOpstePrakse()
        {
            JeDodeljenPacijentima = new List<Pacijenti>();
        }
    }
}
