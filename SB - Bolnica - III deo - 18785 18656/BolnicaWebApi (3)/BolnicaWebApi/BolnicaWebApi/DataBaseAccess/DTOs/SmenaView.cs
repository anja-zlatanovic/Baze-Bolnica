using DataBaseAccess.Entiteti;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBaseAccess.DTOs
{
    public class SmenaView
    {
        public  int ID { get; set; }

        public  string TipSmene { get; set; }

        public  IList<StomatologView>? StomatoloziIzSmene { get; set; }
        public SmenaView()
        {
            StomatoloziIzSmene = new List<StomatologView>();
        }

        public SmenaView(Smena s)
        {
            ID = s.ID;
            TipSmene = s.TipSmene;
            StomatoloziIzSmene = DataProvider.vratiSveStomatologeIzSmene(s.ID);
        }


    }
}
