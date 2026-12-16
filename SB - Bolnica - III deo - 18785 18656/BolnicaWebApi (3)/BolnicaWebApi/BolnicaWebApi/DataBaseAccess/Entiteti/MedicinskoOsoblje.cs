using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBaseAccess.Entiteti
{
    public class MedicinskoOsoblje : Osoblje
    {
        public virtual int GodineRadnogStaza { get; set; }

        public MedicinskoOsoblje()
        { 
        }
    }
}
