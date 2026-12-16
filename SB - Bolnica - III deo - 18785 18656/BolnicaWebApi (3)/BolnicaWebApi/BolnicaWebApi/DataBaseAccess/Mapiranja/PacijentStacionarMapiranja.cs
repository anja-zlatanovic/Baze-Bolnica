using DataBaseAccess.Entiteti;
using FluentNHibernate.Mapping;
using NHibernate.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBaseAccess.Mapiranja
{
    public class PacijentStacionarMapiranja : SubclassMap<PacijentStacionar>
    {
        public PacijentStacionarMapiranja() 
        {
            Table("PACIJENTSTACIONAR");

            KeyColumn("JMBG");

            Map(x => x.DatumPrijema, "DATUMPRIJEMA");
            Map(x => x.DatumOtpusta, "DATUMOTPUSTA");
            Map(x => x.SifraOdeljenja, "SIFRAODELJENJA");
            Map(x => x.JMBGLekaraSpecijaliste, "JMBG_LEKARASPECIJALISTE");

            //References(x => x.NalaziSeUOdeljenju).Column("SIFRAODELJENJA").Not.Insert().Not.Update().Cascade.None();
            //        References(x => x.LekariSpecijalisti)
            //.Column("JMBG_LEKARASPECIJALISTE")
            //.Not.LazyLoad()
            //.Cascade.None();

            References(x => x.LekariSpecijalisti).Column("JMBG_LEKARASPECIJALISTE").Not.Insert()
                .Not.Update()
                .Cascade.None();

            //.Column("JMBG_LEKARASPECIJALISTE")
            //.Not.LazyLoad()
            //.Cascade.None();



            //VEZA KA LEKARU SPECIJALISTI
        }

    }
}

// kad bi se otkomentarisalo map za jmbgLekarSpec prikazao bi se jmbg u objektu