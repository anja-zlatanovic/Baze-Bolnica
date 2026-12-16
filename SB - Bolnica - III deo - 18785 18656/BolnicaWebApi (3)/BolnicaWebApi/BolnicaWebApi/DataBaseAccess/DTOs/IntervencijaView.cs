using DataBaseAccess.Entiteti;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DataBaseAccess.DTOs
{
    public class IntervencijaView
    {
        public int ID { get; set; }

        public DateTime DatumIntervencije { get; set; }

        public string  VrstaIntervencije { get; set; }

        public string? JmbgStomatologa { get; set; }

        public StomatologView? Stomatolog { get; set; }

        public IntervencijaView() { }

        public IntervencijaView(Intervencija intervencija)
        {
            ID = intervencija.ID;
            VrstaIntervencije = intervencija.VrstaIntervencije;
            DatumIntervencije = intervencija.DatumIntervencije;
            ////////
            JmbgStomatologa = intervencija.JmbgStomatologa;
            if(intervencija.Stomatolog != null)
            {
                Stomatolog = DataProvider.GetStomatolog(intervencija.Stomatolog.Jmbg);
            }
            
            
            

            
        }
    }
}


/*
 public class Intervencija
    {
        public virtual int ID { get; set; }

        public virtual DateTime DatumIntervencije { get; set; }

        public virtual string VrstaIntervencije { get; set; }

        public virtual string JmbgStomatologa {  get; set; }

        public virtual Stomatolog Stomatolog { get; set; }

        public Intervencija()
        {

        }
    }
 */