using DataBaseAccess.Entiteti;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentNHibernate.Mapping;

namespace DataBaseAccess.Mapiranja
{
    class OdeljenjeMapiranja : ClassMap<Odeljenje>
    {
        public OdeljenjeMapiranja()
        {
            Table("ODELJENJE");

            //mapiranje primarnog kljuca
            Id(x => x.Sifra, "SIFRA").GeneratedBy.Assigned();

            //mapiranje svojstva
            Map(x=>x.Tip,"TIP");
            Map(x=>x.DatumIzgradnje,"DATUMIZGRADNJE");
            Map(x=>x.JmbgHigijenicar,"JMBG_HIGIJENICARA");
            Map(x=>x.JmbgSpecijalista,"JMBG_LEKARASPECIJALISTE");
            Map(x => x.NazivBolnice, "NAZIV_BOLNICE");

            //mapiranje veze 1:N Bolnica-Odeljenje
            References(x => x.PripadaBolnici).Column("NAZIV_BOLNICE").Not.Insert()
                .Not.Update()
                .Cascade.None();

            HasMany(x => x.PacijentiStacionari).KeyColumn("SIFRAODELJENJA").Cascade.All().Inverse();

            References(x => x.ImaLekare).Column("JMBG_LEKARASPECIJALISTE").Not.Insert()
                .Not.Update()
                .Cascade.None();

            References(x => x.Higijenicar).Column("JMBG_HIGIJENICARA").Not.Insert().Not.Update().Cascade.None();

            //References(x => x.PripadaBolnici).Column("NAZIV_BOLNICE").LazyLoad();
        }
    }
}
