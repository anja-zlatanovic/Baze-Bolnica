using DataBaseAccess.Entiteti;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBaseAccess.DTOs
{
    public class MedicinskoOsobljeView :OsobljeView
    {
        public int GodineRadnogStaza { get; set; }

        public MedicinskoOsobljeView() { }

        public MedicinskoOsobljeView(MedicinskoOsoblje m) :base(m)
        {
            GodineRadnogStaza = m.GodineRadnogStaza;
        }

        public MedicinskoOsobljeView(string jmbg, string ime, string prezime, string nazivBolnice, int god)
            : base(jmbg, ime, prezime, nazivBolnice)
        {
            this.GodineRadnogStaza = god;
        }
    }
}
