using FluentNHibernate.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataBaseAccess.Entiteti;

namespace DataBaseAccess.Mapiranja
{
    class BolnicaMapiranja : ClassMap<Bolnica>
    {
        public BolnicaMapiranja()
        {
            Table("BOLNICA");

            Id(x => x.Naziv, "NAZIV").GeneratedBy.Assigned();

            //mapiranja veze 1:N

            HasMany(x => x.Odeljenja).KeyColumn("NAZIV_BOLNICE").Cascade.All().Inverse(); 
            HasMany(x=>x.Osoblja).KeyColumn("NAZIV_BOLNICE").Cascade.All().Inverse();
            HasMany(x=>x.Pacijent).KeyColumn("NAZIV_BOLNICE").Cascade.All().Inverse();

        }
    }
}
