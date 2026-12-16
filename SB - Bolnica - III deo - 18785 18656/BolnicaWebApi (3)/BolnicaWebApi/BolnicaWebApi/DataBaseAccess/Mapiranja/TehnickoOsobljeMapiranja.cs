using DataBaseAccess.Entiteti;
using FluentNHibernate.Mapping;

public class TehnickoOsobljeMapiranja : SubclassMap<TehnickoOsoblje>
{
    public TehnickoOsobljeMapiranja()
    {
        Table("TEHNICKOOSOBLJE");

        KeyColumn("JMBG");

        Map(x => x.Struka, "STRUKA");

        HasMany(x => x.StomatoloskeStolice).KeyColumn("JMBG_TEHNICKOGOSOBLJA").Cascade.All().Inverse();
    }
}
