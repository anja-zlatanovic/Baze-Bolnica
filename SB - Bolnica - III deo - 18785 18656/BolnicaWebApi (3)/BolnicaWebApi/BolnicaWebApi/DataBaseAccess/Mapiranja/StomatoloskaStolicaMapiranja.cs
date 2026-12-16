using FluentNHibernate.Mapping;
using DataBaseAccess.Entiteti;
public class StomatoloskaStolicaMapiranja : ClassMap<DataBaseAccess.Entiteti.StomatoloskaStolica>
{
    public StomatoloskaStolicaMapiranja()
    {
        Table("STOMATOLOSKASTOLICA");

        Id(x => x.ID, "ID").GeneratedBy.Assigned();

        Map(x => x.DatumProizvodnje, "DATUMPROIZVODNJE");
        Map(x => x.Proizvodjac, "PROIZVODJAC");
        
        References(x => x.TehnickoOsoblje).Column("JMBG_TEHNICKOGOSOBLJA").Cascade.None();
        References(x => x.Stomatolog).Column("JMBG_STOMATOLOGA").Cascade.None();
    }
}
