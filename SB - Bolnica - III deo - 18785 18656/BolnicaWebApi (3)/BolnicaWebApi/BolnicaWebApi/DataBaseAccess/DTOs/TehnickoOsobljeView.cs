using DataBaseAccess.Entiteti;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBaseAccess.DTOs
{
    public class TehnickoOsobljeView :NemedicinskoOsobljeView
    {
        public string Struka { get; set; }

        public IList<StomatoloskeStoliceView> StomatoloskeStolice { get; set; }

        public TehnickoOsobljeView()
        { 
            StomatoloskeStolice = new List<StomatoloskeStoliceView>();
        }

        public TehnickoOsobljeView(TehnickoOsoblje th) : base(th)
        {
            Struka = th.Struka;
            StomatoloskeStolice = DataProvider.vratiStomStoliceTehnickogOsoblja(th.Jmbg);
        }
    }
}
