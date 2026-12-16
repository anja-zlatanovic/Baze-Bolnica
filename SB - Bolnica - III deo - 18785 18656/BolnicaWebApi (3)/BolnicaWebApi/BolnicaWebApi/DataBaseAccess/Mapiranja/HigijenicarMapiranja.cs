using DataBaseAccess.Entiteti;
using FluentNHibernate.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBaseAccess.Mapiranja
{
    public class HigijenicarMapiranja : SubclassMap<Higijenicar>
    {
        public HigijenicarMapiranja()
        {
            Table("HIGIJENICAR");

            KeyColumn("JMBG");

            Map(x => x.SifraOdeljenja, "SIFRAODELJENJA");

            // Povezivanje sa Odeljenje sa kaskadom brisanja
            References(x => x.Odeljenje)
                .Column("SIFRAODELJENJA")
                .Not.Insert()
                .Not.Update()
                .Cascade.All(); // Omogućava kaskadno brisanje
        }
    }

}
