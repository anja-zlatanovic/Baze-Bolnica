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
    public class LekarOpstePrakseMapiranja:SubclassMap<LekarOpstePrakse>
    {
        public LekarOpstePrakseMapiranja()
        {
            Table("LEKAROPSTEPRAKSE");

            KeyColumn("JMBG");

            Map(x => x.BrojOrdinacije, "BROJORDINACIJE");

            HasMany(x => x.JeDodeljenPacijentima).KeyColumn("JMBG_LEKARAOPSTEPRAKSE").Cascade.All().Inverse();
        }
    }
}
