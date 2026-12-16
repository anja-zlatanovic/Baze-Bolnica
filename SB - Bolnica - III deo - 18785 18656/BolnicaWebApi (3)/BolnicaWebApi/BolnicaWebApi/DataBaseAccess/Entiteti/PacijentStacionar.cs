using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBaseAccess.Entiteti
{
    public class PacijentStacionar : Pacijenti
    {
        public virtual DateTime DatumPrijema { get; set; }

        public virtual DateTime DatumOtpusta { get; set; }

        public virtual string SifraOdeljenja { get; set; }

        public virtual string  JMBGLekaraSpecijaliste { get; set; }

        public virtual Odeljenje NalaziSeUOdeljenju { get; set; }

        public virtual LekarSpecijalista LekariSpecijalisti { get; set; }

        public PacijentStacionar() 
        {
            
        }

    }
}
