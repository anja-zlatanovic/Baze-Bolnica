using DataBaseAccess.Entiteti;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBaseAccess.DTOs
{
    public class BolnicaView
    {
        public string Naziv { get; set; }

        public  IList<OdeljenjeView> Odeljenja { get; set; }

        public  IList<OsobljeView> Osoblja { get; set; }

        public  IList<PacijentiView> Pacijenti { get; set; }

        public BolnicaView()
        {
            Odeljenja = new List<OdeljenjeView>();
            Osoblja = new List<OsobljeView>();
            Pacijenti = new List<PacijentiView>();

        }

        public BolnicaView(Bolnica b)
        {
            this.Naziv = Naziv;
            Odeljenja = DataProvider.vratiOdeljenja();
            Osoblja = DataProvider.vratiSvaOsoblja();
            Pacijenti = DataProvider.vratiPacijente();
        }

        
    }
}
