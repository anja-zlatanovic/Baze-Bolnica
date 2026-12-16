using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBaseAccess.Entiteti
{
    public class StomatoloskaStolica
    {
        public virtual int ID { get; set; }

        public virtual string Proizvodjac { get; set; }

        public virtual DateTime DatumProizvodnje { get; set; }

        public virtual string JMBGStomatologa { get; set; }

        public virtual string JMBGTehnickogOsoblja { get; set; }

        public virtual Stomatolog Stomatolog { get; set; }

        public virtual TehnickoOsoblje TehnickoOsoblje { get; set; }

        public StomatoloskaStolica()
        {

        }
    }
}
