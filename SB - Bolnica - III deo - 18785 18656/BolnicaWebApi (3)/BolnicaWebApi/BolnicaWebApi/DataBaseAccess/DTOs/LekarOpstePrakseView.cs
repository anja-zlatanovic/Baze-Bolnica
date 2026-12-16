using DataBaseAccess.Entiteti;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBaseAccess.DTOs
{
    public class LekarOpstePrakseView : MedicinskoOsobljeView
    {
        public int  BrojOrdinacije { get; set; }

        public  IList<PacijentiView> JeDodeljenPacijentima { get; set; }

        public LekarOpstePrakseView()
        {
            JeDodeljenPacijentima = new List<PacijentiView>();
        }

        public LekarOpstePrakseView(LekarOpstePrakse lekar) :base(lekar)
        {
            BrojOrdinacije = lekar.BrojOrdinacije;
            JeDodeljenPacijentima = DataProvider.vratiSvePacijenteJednogLekara(lekar.Jmbg);
        }



    }
}




