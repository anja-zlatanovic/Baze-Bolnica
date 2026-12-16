using DataBaseAccess.Entiteti;
using FluentNHibernate.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBaseAccess.Mapiranja
{
    public class LekarSpecijalistaMapiranja : SubclassMap<LekarSpecijalista>
    {
        public LekarSpecijalistaMapiranja()
        {
            Table("LEKARSPECIJALISTA");

            KeyColumn("JMBG");

            Map(x => x.Specijalnost, "SPECIJALNOST");

            HasMany(x => x.ZaduzenZaOdeljenja).KeyColumn("JMBG_LEKARASPECIJALISTE").Cascade.All().Inverse();

            HasMany(x => x.PratiPacijenteStacionare).KeyColumn("JMBG_LEKARASPECIJALISTE").Cascade.All().Inverse();
        }
    }
}