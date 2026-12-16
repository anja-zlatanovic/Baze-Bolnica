using DataBaseAccess.Entiteti;
using FluentNHibernate.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBaseAccess.Mapiranja
{
    public class SmenaMapiranja : ClassMap<Smena>
    {
        public SmenaMapiranja()
        {
            Table("SMENA");

            Id(x => x.ID, "ID").GeneratedBy.Assigned();

            Map(x => x.TipSmene, "TIPSMENE");

            HasMany(x => x.StomatoloziIzSmene).KeyColumn("ID_Smene").Cascade.All().Inverse();
        }
    }
}
