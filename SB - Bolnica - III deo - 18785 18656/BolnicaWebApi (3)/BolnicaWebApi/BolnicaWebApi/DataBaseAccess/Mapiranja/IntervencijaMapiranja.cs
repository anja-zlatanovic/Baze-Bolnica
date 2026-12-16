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
    public class IntervencijaMapiranja : ClassMap<Intervencija>
    {
        public IntervencijaMapiranja()
        {
            Table("INTERVENCIJA");

            Id(x => x.ID, "ID").GeneratedBy.Assigned();

            Map(x => x.VrstaIntervencije, "VRSTAINTERVENCIJE");
            Map(x => x.DatumIntervencije, "DATUM");
            Map(x => x.JmbgStomatologa, "JMBG_Stomatologa");


            References(x => x.Stomatolog).Column("JMBG_Stomatologa").Not.Insert()
                .Not.Update()
                .Cascade.None();

            //References(x => x.Stomatolog).Column("JMBG_Stomatologa");

        }

    }
}
