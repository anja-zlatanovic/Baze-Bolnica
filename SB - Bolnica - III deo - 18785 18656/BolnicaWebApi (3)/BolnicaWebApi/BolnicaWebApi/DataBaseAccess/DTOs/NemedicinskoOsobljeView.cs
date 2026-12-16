using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataBaseAccess.Entiteti;

namespace DataBaseAccess.DTOs
{
    public class NemedicinskoOsobljeView : OsobljeView
    {
        public NemedicinskoOsobljeView() { }

        public NemedicinskoOsobljeView(NemedicinskoOsoblje nm) :base(nm)
        {

        }
    }
}
