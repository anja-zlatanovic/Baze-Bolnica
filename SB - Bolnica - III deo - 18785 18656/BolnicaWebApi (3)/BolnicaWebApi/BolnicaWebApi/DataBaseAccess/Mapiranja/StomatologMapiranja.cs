using DataBaseAccess.Entiteti;
using FluentNHibernate.Mapping;

public class StomatologMapiranja : SubclassMap<Stomatolog>
{
    public StomatologMapiranja()
    {
        Table("STOMATOLOG");

        KeyColumn("JMBG");

        Map(x => x.IDSmene).Column("ID_SMENE");


       // References(x => x.RadiNaStomStolici).Column("JMBG_STOMATOLOGA");
      

        HasMany(x => x.Intervencije)
            .KeyColumn("JMBG_STOMATOLOGA")
            .Cascade.All()
            .Inverse();

        HasMany(x => x.PacijentiAmbulanta)
            .KeyColumn("JMBG_STOMATOLOGA")
            .Cascade.All()
            .Inverse();
    }
}
