using NHibernate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentNHibernate.Cfg;
using FluentNHibernate.Cfg.Db;
using DataBaseAccess.Mapiranja;


namespace DataBaseAccess
{
    class DataLayer
    {
        private static ISessionFactory _factory = null;
        private static object objlock = new object();

        //funkcija na zahtev otvaranja sesije

        public static ISession GetSession()
        {
            if(_factory == null)
            {
                lock(objlock)
                {
                    if (_factory == null)
                        _factory = CreateSessionFactory();
                }
            }
            return _factory.OpenSession();
        }

        //konfiguracija i kreiranje session factory

        private static ISessionFactory CreateSessionFactory()
        {
            try
            {
                var cfg = OracleManagedDataClientConfiguration.Oracle10
                    .ConnectionString(c =>
                    c.Is("DATA SOURCE = gislab-oracle.elfak.ni.ac.rs:1521/SBP_PDB;PERSIST SECURITY INFO=True;USER ID=S18785;Password=S18656"));



                return Fluently.Configure()
                    .Database(cfg.ShowSql())
                    .Mappings(m => m.FluentMappings.AddFromAssemblyOf<BolnicaMapiranja>())
                    .BuildSessionFactory();
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Greška u kreiranju SessionFactory: {ex.Message}");
                return null;
            
            //System.Windows.Forms.MessageBox.Show(ex.Message);
            //return null;
            }
        }
    }
}
