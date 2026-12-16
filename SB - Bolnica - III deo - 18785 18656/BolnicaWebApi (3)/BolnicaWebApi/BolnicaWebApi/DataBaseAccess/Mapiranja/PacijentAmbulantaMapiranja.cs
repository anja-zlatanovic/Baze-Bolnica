using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataBaseAccess.Entiteti;
using FluentNHibernate.Mapping;


namespace DataBaseAccess.Mapiranja
{
    public class PacijentAmbulantaMapiranja:SubclassMap<PacijentAmbulanta>
    {
        public PacijentAmbulantaMapiranja()
        {
            Table("PACIJENTAMBULANTA");

            KeyColumn("JMBG");

            Map(x => x.Adresa, "ADRESA");
            Map(x => x.JMBGStomatologa, "JMBG_STOMATOLOGA");


            //References(x => x.Stomatolog).Column("JMBG_STOMATOLOGA").Not.Insert()
            //    .Not.Update()
            //    .Cascade.None();
            //.Not.Nullable()
            //.LazyLoad();
        }
    }
}
