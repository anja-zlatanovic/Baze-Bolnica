using DataBaseAccess.Entiteti;
using FluentNHibernate.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBaseAccess.Mapiranja
{
    public class NemedicinskoOsobljeMapiranja : SubclassMap<NemedicinskoOsoblje>
    {
        public NemedicinskoOsobljeMapiranja()
        {
            Table("NEMEDICINSKOOSOBLJE");

            KeyColumn("JMBG");
        }
    }
}
