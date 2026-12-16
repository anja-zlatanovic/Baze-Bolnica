using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBaseAccess.Entiteti
{
    public class TehnickoOsoblje:NemedicinskoOsoblje
    {
        public virtual string Struka { get; set; }

        public virtual IList<StomatoloskaStolica> StomatoloskeStolice {  get; set; }

        public TehnickoOsoblje() 
        {
            StomatoloskeStolice = new List<StomatoloskaStolica>();
        }
    }
}
