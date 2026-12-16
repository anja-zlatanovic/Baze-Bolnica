using DataBaseAccess.Entiteti;
using FluentNHibernate.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBaseAccess.Mapiranja
{
    public class PacijentiMapiranje:ClassMap<Pacijenti>
    {
        public PacijentiMapiranje() 
        {
            //Mapiranje tabela
            Table("PACIJENTI");

            //Mapiraanje primarnog kljuca

            Id(x => x.Jmbg, "JMBG").GeneratedBy.Assigned();

            //Mapiranje svojstva
            Map(x => x.Ime, "IME");
            Map(x => x.Prezime, "PREZIME");
            Map(x => x.NazivBolnice, "NAZIV_BOLNICE");
            Map(x => x.JmbgLekarOpstePrakse, "JMBG_LEKARAOPSTEPRAKSE");

            // mapiranja veza
            References(x => x.PacijentUBolnici).Column("NAZIV_BOLNICE").Not.Insert()
                .Not.Update()
                .Cascade.None();

            References(x => x.LekarOpstePrakse)
            .Column("JMBG_LEKARAOPSTEPRAKSE").Not.Insert()
                .Not.Update()
            .Cascade.None();

        }
    }
}
