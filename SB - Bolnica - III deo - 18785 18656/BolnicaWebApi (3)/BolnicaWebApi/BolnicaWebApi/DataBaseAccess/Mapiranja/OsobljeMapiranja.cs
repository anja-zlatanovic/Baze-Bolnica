using DataBaseAccess.Entiteti;
using FluentNHibernate.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBaseAccess.Mapiranja
{
    public class OsobljeMapiranja : ClassMap<Osoblje>
    {
        public OsobljeMapiranja()
        {
            Table("OSOBLJE");

            //mapiranje primarnog kljuca
            Id(x => x.Jmbg, "JMBG").GeneratedBy.Assigned();

            Map(x => x.NazivBolnice, "NAZIV_BOLNICE");
            Map(x => x.Ime, "IME");
            Map(x => x.Prezime, "PREZIME");


            // mapiranja veza
            References(x => x.RadiUBolnici).Column("NAZIV_BOLNICE").Not.Insert()
                .Not.Update()
                .Cascade.None(); ;


        }

    }
}
