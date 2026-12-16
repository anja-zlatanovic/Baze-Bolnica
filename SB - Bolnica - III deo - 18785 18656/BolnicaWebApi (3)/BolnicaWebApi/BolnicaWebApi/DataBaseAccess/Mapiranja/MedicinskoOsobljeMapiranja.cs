using DataBaseAccess.Entiteti;
using FluentNHibernate.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBaseAccess.Mapiranja
{
    public class MedicinskoOsobljeMapiranja:SubclassMap<MedicinskoOsoblje>
    {
        public MedicinskoOsobljeMapiranja() 
        {
            Table("MEDICINSKOOSOBLJE");

            KeyColumn("JMBG");

            Map(x => x.GodineRadnogStaza, "GODINERADNOGSTAZA");
        }
    }
}
