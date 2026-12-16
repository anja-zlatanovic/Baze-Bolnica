using DataBaseAccess.Entiteti;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DataBaseAccess.DTOs
{
    public class StomatoloskeStoliceView
    {
        public int ID { get; set; }

        public string Proizvodjac { get; set; }

        public DateTime DatumProizvodnje { get; set; }

        public string JMBGStomatologa { get; set; }

        public string JMBGTehnickogOsoblja { get; set; }

        public StomatologView? Stomatolog { get; set; }

        public TehnickoOsobljeView? TehnickoOsoblje { get; set; }

        public StomatoloskeStoliceView()
        {

        }

        public StomatoloskeStoliceView(StomatoloskaStolica st)
        {
            ID = st.ID;
            Proizvodjac = st.Proizvodjac;
            DatumProizvodnje = st.DatumProizvodnje;
            Stomatolog = DataProvider.GetStomatolog(st.Stomatolog.Jmbg);
            JMBGStomatologa = st.Stomatolog.Jmbg;
            JMBGTehnickogOsoblja = st.TehnickoOsoblje.Jmbg;
            TehnickoOsoblje = DataProvider.GetTehnickoOsoblje(st.TehnickoOsoblje.Jmbg);
        }

    }
}


