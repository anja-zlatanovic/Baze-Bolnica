using NHibernate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataBaseAccess.DTOs;
using DataBaseAccess.Entiteti;
using System.Security.Authentication;

namespace DataBaseAccess
{
    public class DataProvider
    {
        #region Bolnica

        public static BolnicaView VratiBolnicu()
        {
            BolnicaView bolnica = new BolnicaView();

            try
            {
                ISession s = DataLayer.GetSession();
                Bolnica b = s.Load<Bolnica>("Health Clinic");

                bolnica = new BolnicaView(b);
            }
            catch(Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return bolnica;
        }

        #endregion


        #region Odeljenje


        public static OdeljenjeView vratiOdeljenje(string sifra)
        {
            OdeljenjeView o = new OdeljenjeView();
            try
            {
                ISession s = DataLayer.GetSession();

                Odeljenje odeljenje = s.Load<Odeljenje>(sifra);

                o = new OdeljenjeView(odeljenje);

                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
            }
            return o;
        }

        public static OdeljenjeView GetOdeljenje(string sifra)
        {
            OdeljenjeView sb = new OdeljenjeView();

            try
            {
                ISession s = DataLayer.GetSession();

                Odeljenje odeljenje = s.Load<Odeljenje>(sifra);

                sb.Sifra = sifra;
                sb.Tip = odeljenje.Tip;
                sb.DatumIzgradnje = odeljenje.DatumIzgradnje;
                sb.NazivBolnice = odeljenje.NazivBolnice;
                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return sb;
        }


        public static List<OdeljenjeView> vratiOdeljenja()
        {
            List<OdeljenjeView> odeljenja = new List<OdeljenjeView>();
            try
            {
                ISession s = DataLayer.GetSession();

                IEnumerable<Odeljenje> o = s.Query<Odeljenje>();

                foreach (Odeljenje p in o)
                {
                    odeljenja.Add(new OdeljenjeView(p));
                }
                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return odeljenja;
        }

        public static void dodajOdeljenje(OdeljenjeView o)
        {
            try
            {
                ISession s = DataLayer.GetSession();
                Odeljenje odeljenje = new Odeljenje();

                Odeljenje test = s.Get<Odeljenje>(o.Sifra);

                if(test != null)
                {
                    throw new Exception("Vec postoji odeljenje sa zadatom sifrom");
                }

                odeljenje.Sifra = o.Sifra;
                odeljenje.DatumIzgradnje = o.DatumIzgradnje;
                odeljenje.Tip = o.Tip;
                odeljenje.NazivBolnice = o.NazivBolnice;
                odeljenje.JmbgHigijenicar = o.JmbgHigijenicar;
                odeljenje.JmbgSpecijalista = o.JmbgSpecijalista;

                odeljenje.PripadaBolnici = s.Load<Bolnica>(o.NazivBolnice);

                s.Save(odeljenje);
                s.Flush();
                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
            }
        }
        
        public static void IzmeniOdeljenje(string sifra, string tip, string jmbgSpecijaliste, string jmbgHigijenicara)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                Odeljenje oTest = s.Get<Odeljenje>(sifra);
                LekarSpecijalista lTest = s.Get<LekarSpecijalista>(jmbgSpecijaliste);
                Higijenicar hTest = s.Get<Higijenicar>(jmbgHigijenicara);

                if(oTest == null || lTest == null || hTest == null || string.IsNullOrEmpty(tip))
                {
                    throw new Exception("Podaci nisu validni");
                }

                Odeljenje odeljenje = s.Load<Odeljenje>(sifra);
                
                odeljenje.Tip = tip;
                odeljenje.JmbgHigijenicar = jmbgHigijenicara;
                odeljenje.JmbgSpecijalista = jmbgSpecijaliste;

                s.SaveOrUpdate(odeljenje);
                s.Flush();

                s.Close();
            }
            catch(Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

        public static void obrisiOdeljenje(string id)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                Odeljenje o = s.Load<Odeljenje>(id);

                s.Delete(o);

                s.Flush();

                s.Close();

            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

        public static List<PacijentiStacionariView> vratiPacijenteStacionareIzOdeljenja(string sifra)
        {
            List<PacijentiStacionariView> pacijentiStacionari = new List<PacijentiStacionariView>();

            try
            {
                ISession s = DataLayer.GetSession();

                
                Odeljenje odeljenje = s.Load<Odeljenje>(sifra);

                
                foreach (PacijentStacionar pacijent in odeljenje.PacijentiStacionari)
                {
                    PacijentiStacionariView psp = new PacijentiStacionariView(pacijent);

                    pacijentiStacionari.Add(psp);
                }

                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }

            return pacijentiStacionari;
        }



        #endregion



        #region Pacijenti
        public static List<PacijentiView> vratiPacijente()
        {
            List<PacijentiView> pacijenti = new List<PacijentiView>();
            try
            {
                ISession s = DataLayer.GetSession();

                IEnumerable<Pacijenti> gs =s.Query<Pacijenti>();

                foreach (Pacijenti g in gs)
                {
                    pacijenti.Add(new PacijentiView(g));
                }
                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }

            return pacijenti;
        }

        public static PacijentiView vratiPacijenta(string JMBG)
        {
            PacijentiView pa = new PacijentiView();
            try
            {
                ISession s = DataLayer.GetSession();
                Pacijenti p = s.Load<Pacijenti>(JMBG);
                pa = new PacijentiView(p);
                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
            }
            return pa;
        }

        public static void obrisiPacijenta(string JMBG)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                Pacijenti p = s.Load<Pacijenti>(JMBG);

                s.Delete(p);
                s.Flush();

                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

       

        #endregion

        #region Pacijent Ambulanta

        public static List<PacijentiAmbulantaView> vratiSvePacijenteAmbulanta()
        {
            List<PacijentiAmbulantaView> pacijenti = new List<PacijentiAmbulantaView>();

            try
            {
                ISession s = DataLayer.GetSession();
                IEnumerable<PacijentAmbulanta> podaci = s.Query<PacijentAmbulanta>();

                foreach (PacijentAmbulanta p in podaci)
                {
                    pacijenti.Add(new PacijentiAmbulantaView(p));
                }
                s.Close();
            }
            catch (Exception e)
            {

                Console.WriteLine(e.Message);
            }
            return pacijenti;
        }

        public static PacijentiAmbulantaView vratiPacijentaAmbulantu(string JMBG)
        {
            PacijentiAmbulantaView pa = new PacijentiAmbulantaView();
            try
            {
                ISession s = DataLayer.GetSession();
                PacijentAmbulanta p = s.Load<PacijentAmbulanta>(JMBG);
                pa = new PacijentiAmbulantaView(p);
                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
            }
            return pa;
        }

        public static void dodajPacijentaAmbulantu(PacijentiAmbulantaView pa)
        {
            try
            {
                using (ISession s = DataLayer.GetSession())
                {
                    PacijentAmbulanta pacijent = new PacijentAmbulanta();

                    Pacijenti p = s.Get<Pacijenti>(pa.Jmbg);
                    Osoblje o = s.Get<Osoblje>(pa.Jmbg);

                    if (p != null || o != null)
                    {
                        throw new Exception("Neko sa datim JMBG-om vec postoji");
                    }

                    Stomatolog stomatolog = s.Load<Stomatolog>(pa.JMBGStomatologa);
                    LekarOpstePrakse lekar = s.Load<LekarOpstePrakse>(pa.JmbgLekarOpstePrakse);
                    Bolnica bolnica = s.Load<Bolnica>(pa.NazivBolnice);

                    if (stomatolog == null)
                    {
                        throw new Exception("Stomatolog sa zadatim JMBG-om nije pronadjen");
                    }

                    if (lekar == null)
                    {
                        throw new Exception("Lekar opste prakse sa zadatim JMBG-om nije pronadjen");
                    }

                    if (bolnica == null)
                    {
                        throw new Exception("Bolnica sa zadatim nazivom nije pronadjena");
                    }

                    pacijent.Jmbg = pa.Jmbg;
                    pacijent.Ime = pa.Ime;
                    pacijent.Prezime = pa.Prezime;
                    pacijent.Adresa = pa.Adresa;
                    pacijent.LekarOpstePrakse = lekar;
                    pacijent.JmbgLekarOpstePrakse = pa.JmbgLekarOpstePrakse;
                    pacijent.Stomatolog = stomatolog;
                    pacijent.JMBGStomatologa = pa.JMBGStomatologa;
                    pacijent.NazivBolnice = pa.NazivBolnice;
                    pacijent.PacijentUBolnici = bolnica;

                    s.SaveOrUpdate(pacijent);
                    s.Flush();
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                throw;
            }
        }



          public static void obrisiPacijentaAmbulanta(string jmbg)
          {
              try
              {
                ISession s = DataLayer.GetSession();

                  PacijentAmbulanta pacijent = s.Load<PacijentAmbulanta>(jmbg);

                  s.Delete(pacijent);

                  s.Flush();

                  Console.WriteLine("Uspesno ste obrisali pacijenta ambulanta");

                  s.Close();

              }
              catch (Exception e)
              {
                  Console.WriteLine (e.Message);
              }
          }

        public static void izmeniPacijantaAmbulanta(PacijentiAmbulantaView p)
        {
            try
            {
                if (string.IsNullOrEmpty(p.Jmbg))
                {
                    throw new ArgumentNullException("JMBG za pacijenta je null ili prazan.");
                }
                if (string.IsNullOrEmpty(p.JMBGStomatologa) || string.IsNullOrEmpty(p.JmbgLekarOpstePrakse))
                {
                    throw new ArgumentNullException("JMBG stomatologa ili lekara opšte prakse je null ili prazan.");
                }

                ISession s = DataLayer.GetSession();
                PacijentAmbulanta pacijent = s.Load<PacijentAmbulanta>(p.Jmbg);
                if (pacijent == null)
                {
                    throw new Exception("Nevalidan JMBG");
                }

                Stomatolog stomatolog = s.Get<Stomatolog>(p.JMBGStomatologa);
                LekarOpstePrakse lekar = s.Get<LekarOpstePrakse>(p.JmbgLekarOpstePrakse);

                if (stomatolog == null || lekar == null)
                {
                    throw new Exception("Podaci nisu validni");
                }

                pacijent.Adresa = p.Adresa;
                pacijent.JmbgLekarOpstePrakse = p.JmbgLekarOpstePrakse;
                pacijent.LekarOpstePrakse = lekar;
                pacijent.JMBGStomatologa = p.JMBGStomatologa;
                pacijent.Stomatolog = stomatolog;

                s.SaveOrUpdate(pacijent);
                s.Flush();
                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }


        #endregion

        #region Pacijent Stacionar

        public static List<PacijentiStacionariView> vratiSvePacijenteStacionare()
        {
            List<PacijentiStacionariView> pacijenti = new List<PacijentiStacionariView>();

            try
            {
                ISession s = DataLayer.GetSession();
                IEnumerable<PacijentStacionar> podaci = s.Query<PacijentStacionar>();

                foreach (PacijentStacionar p in podaci)
                {
                    pacijenti.Add(new PacijentiStacionariView(p));
                }
                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return pacijenti;
        }

        public static PacijentiStacionariView vratiPacijentaStacionara(string id)
        {
            PacijentiStacionariView ps = new PacijentiStacionariView();
            try
            {
                ISession s = DataLayer.GetSession();
                PacijentStacionar p = s.Load<PacijentStacionar>(id);

                ps = new PacijentiStacionariView(p);
                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return ps;
        }

        public static void izmeniPacijentaStacionara(PacijentiStacionariView stb)
        {
            try
            {

                if (string.IsNullOrEmpty(stb.Jmbg))
                {
                    throw new ArgumentNullException("JMBG za pacijenta je null ili prazan.");
                }
                if (string.IsNullOrEmpty(stb.JMBGLekaraSpecijaliste) || string.IsNullOrEmpty(stb.JmbgLekarOpstePrakse))
                {
                    throw new ArgumentNullException("JMBG lekara specijaliste ili lekara opšte prakse je null ili prazan.");
                }


                ISession s = DataLayer.GetSession();
                PacijentStacionar t = s.Load<PacijentStacionar>(stb.Jmbg);

                LekarOpstePrakse lekarOpstePrakse = s.Get<LekarOpstePrakse>(stb.JmbgLekarOpstePrakse);
                if (lekarOpstePrakse == null)
                {
                    Console.WriteLine("Lekar sa datim JMBG-om ne postoji");
                    return;
                }

                LekarSpecijalista lekarSpecijalista = s.Get<LekarSpecijalista>(stb.JMBGLekaraSpecijaliste);
                if (lekarOpstePrakse == null)
                {
                    Console.WriteLine("Lekar sa datim JMBG-om ne postoji");
                    return;
                }

                Odeljenje odeljenje = s.Get<Odeljenje>(stb.SifraOdeljenja);
                if (odeljenje == null)
                {
                    Console.WriteLine("Odeljenje sa datom sifrom ne postoji");
                    return;
                }

                t.LekarOpstePrakse = lekarOpstePrakse;
                t.JmbgLekarOpstePrakse = stb.JmbgLekarOpstePrakse;

                t.LekariSpecijalisti = lekarSpecijalista;
                t.JMBGLekaraSpecijaliste = stb.JMBGLekaraSpecijaliste;

                t.NalaziSeUOdeljenju = odeljenje;
                t.SifraOdeljenja = stb.SifraOdeljenja;

                s.SaveOrUpdate(t);
                s.Flush();

                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine (e.ToString());
            }
        }

        public static void PromeniOdeljenjePacijentaStacionara(string jmbg, string sifra)
        {
            ISession s = DataLayer.GetSession();

            PacijentStacionar test = s.Get<PacijentStacionar>(jmbg);

            if (test == null)
            {
                throw new Exception("Nevalidan JMBG");
            }

            Odeljenje testO = s.Get<Odeljenje>(sifra);

            if(testO == null)
            {
                throw new Exception("Nevalidna sifra odeljenja");
            }


            PacijentStacionar pacijent = s.Load<PacijentStacionar>(jmbg);

            Odeljenje odeljenje = s.Load<Odeljenje>(sifra);

            pacijent.SifraOdeljenja = sifra;
            pacijent.NalaziSeUOdeljenju = odeljenje;

            s.SaveOrUpdate(pacijent);
            s.Flush();

            s.Close();
        }

        public static void dodajPacijentaStacionara(PacijentiStacionariView o)
        {
            try
            {
                ISession s = DataLayer.GetSession();


                Osoblje lk = s.Get<Osoblje>(o.Jmbg);
                Pacijenti p = s.Get<Pacijenti>(o.Jmbg);
                if (lk != null || p != null)
                {
                    throw new Exception("JMBG nije validan");
                }


                PacijentStacionar pacijent = new PacijentStacionar
                {
                    Jmbg = o.Jmbg,
                    Ime = o.Ime,
                    Prezime = o.Prezime,
                    NazivBolnice = o.NazivBolnice,
                    JMBGLekaraSpecijaliste = o.JMBGLekaraSpecijaliste,
                    JmbgLekarOpstePrakse = o.JmbgLekarOpstePrakse,
                    DatumPrijema = o.DatumPrijema,
                    DatumOtpusta = o.DatumOtpusta,
                    SifraOdeljenja = o.SifraOdeljenja

                };

                Bolnica bolnica = s.Load<Bolnica>(pacijent.NazivBolnice);
                Odeljenje odeljenje = s.Load<Odeljenje>(pacijent.SifraOdeljenja);
                LekarSpecijalista lekarSpec = s.Load<LekarSpecijalista>(pacijent.JMBGLekaraSpecijaliste);
                LekarOpstePrakse lekarOp = s.Load<LekarOpstePrakse>(pacijent.JmbgLekarOpstePrakse);

                pacijent.LekarOpstePrakse = lekarOp;
                pacijent.LekariSpecijalisti = lekarSpec;
                pacijent.NalaziSeUOdeljenju = odeljenje;
                pacijent.PacijentUBolnici = bolnica;

                s.Save(pacijent);
                s.Flush();
                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
            }
        }

        public static void obrisiPacijentaStacionara(string JMBG)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                PacijentStacionar p = s.Load<PacijentStacionar>(JMBG);

                s.Delete(p);
                s.Flush();

                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }


        #endregion


        #region Osoblje

        public static List<OsobljeView> vratiSvaOsoblja()
        {
            List<OsobljeView> osoblje = new List<OsobljeView>();
            try
            {
                ISession s = DataLayer.GetSession();
                IEnumerable<Osoblje> o = s.Query<Osoblje>();

                foreach (Osoblje p in o)
                {
                    osoblje.Add(new OsobljeView(p));
                }
                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return osoblje;
        }

        public static void ObrisiOsoblje(string JMBG)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                Osoblje osoblje = s.Load<Osoblje>(JMBG);

                s.Delete(osoblje);

                s.Flush();

                s.Close();
            }
            catch(Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

        public static OsobljeView VratiOsoblje(string jmbg)
        {
            OsobljeView ps = new OsobljeView();
            try
            {
                ISession s = DataLayer.GetSession();
                Osoblje p = s.Load<Osoblje>(jmbg);

                ps = new OsobljeView(p);
                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return ps;
        }



        #endregion

        #region Medicinsko Osoblje

        public static List<MedicinskoOsobljeView> vratiSvaMedicinskaOsoblja()
        {
            List<MedicinskoOsobljeView> osoblje = new List<MedicinskoOsobljeView>();
            try
            {
                ISession s = DataLayer.GetSession();
                IEnumerable<MedicinskoOsoblje> o = s.Query<MedicinskoOsoblje>();

                foreach (MedicinskoOsoblje p in o)
                {
                    osoblje.Add(new MedicinskoOsobljeView(p));
                }
                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return osoblje;
        }

        public static MedicinskoOsobljeView VratiMedicinskoOsoblje(string jmbg)
        {
            MedicinskoOsobljeView ps = new MedicinskoOsobljeView();
            try
            {
                ISession s = DataLayer.GetSession();
                MedicinskoOsoblje p = s.Load<MedicinskoOsoblje>(jmbg);

                ps = new MedicinskoOsobljeView(p);
                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return ps;
        }

        public static void ObrisiMedicinskoOsoblje(string JMBG)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                MedicinskoOsoblje osoblje = s.Load<MedicinskoOsoblje>(JMBG);

                s.Delete(osoblje);

                s.Flush();

                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }


        #endregion

        #region Nemedicinsko Osoblje


        public static List<NemedicinskoOsobljeView> vratiSvaNemedicinskaOsoblja()
        {
            List<NemedicinskoOsobljeView> osoblje = new List<NemedicinskoOsobljeView>();
            try
            {
                ISession s = DataLayer.GetSession();
                IEnumerable<NemedicinskoOsoblje> o = s.Query<NemedicinskoOsoblje>();

                foreach (NemedicinskoOsoblje p in o)
                {
                    osoblje.Add(new NemedicinskoOsobljeView(p));
                }
                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return osoblje;
        }

        public static NemedicinskoOsobljeView VratiNemedicinskoOsoblje(string jmbg)
        {
            NemedicinskoOsobljeView ps = new NemedicinskoOsobljeView();
            try
            {
                ISession s = DataLayer.GetSession();
                NemedicinskoOsoblje p = s.Load<NemedicinskoOsoblje>(jmbg);

                ps = new NemedicinskoOsobljeView(p);
                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return ps;
        }

        public static void ObrisiNemedicinskoOsoblje(string JMBG)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                NemedicinskoOsoblje osoblje = s.Load<NemedicinskoOsoblje>(JMBG);

                s.Delete(osoblje);

                s.Flush();

                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }



        #endregion



        #region Intervencija

        public static List<IntervencijaView> vratiIntervencijeStomatologa(string jmbg)
        {
            List<IntervencijaView> intervencije = new List<IntervencijaView>();
            try
            {
                ISession s = DataLayer.GetSession();
                Stomatolog stomatolog = s.Load<Stomatolog>(jmbg);
                IEnumerable<Intervencija> p = s.Query<Intervencija>();

                foreach (Intervencija pom in p)
                {
                    if (pom.Stomatolog != null && pom.Stomatolog.Jmbg == stomatolog.Jmbg)
                    {
                        intervencije.Add(new IntervencijaView(pom));
                    }
                }
                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
            }
            return intervencije;
        }

        public static List<IntervencijaView> vratiSveIntervencije()
        {
            List<IntervencijaView> intervencije = new List<IntervencijaView>();
            try
            {
                ISession s = DataLayer.GetSession();
                IEnumerable<Intervencija> podaci = s.Query<Intervencija>();

                foreach (Intervencija i in podaci)
                {
                    intervencije.Add(new IntervencijaView(i));
                }

                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return intervencije;
        }

        public static void izmeniIntervenciju(IntervencijaView i)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                Intervencija intervencija = s.Load<Intervencija>(i.ID);

                intervencija.VrstaIntervencije = i.VrstaIntervencije;
                s.SaveOrUpdate(intervencija);
                s.Flush();

                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

        public static IntervencijaView vratiIntervenciju(int id)
        {
            IntervencijaView intervencija = new IntervencijaView();

            try
            {
                ISession s = DataLayer.GetSession();

                Intervencija it = s.Load<Intervencija>(id);

                intervencija = new IntervencijaView(it);

                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return intervencija;
        }

        public static void dodajIntervenciju(IntervencijaView inv)
        {
            try
            {
                if(string.IsNullOrEmpty(inv.VrstaIntervencije) || inv.DatumIntervencije == null)
                {
                    throw new Exception("Podaci nisu validni");
                    
                }

                ISession s = DataLayer.GetSession();

                Intervencija test = s.Get<Intervencija>(inv.ID);
                if (test != null)
                {
                    throw new Exception("Vec postoji neka intervencija sa tim ID-om");
                }
                Stomatolog stomatolog = s.Load<Stomatolog>(inv.JmbgStomatologa);
                Intervencija intervencija = new Intervencija();
                intervencija.VrstaIntervencije = inv.VrstaIntervencije;
                intervencija.DatumIntervencije = inv.DatumIntervencije;
                intervencija.JmbgStomatologa = inv.JmbgStomatologa;
                intervencija.ID = inv.ID;
                intervencija.Stomatolog = stomatolog;


                s.Save(intervencija);
                s.Flush();
                s.Close();
            }
            catch (Exception e)
            {
               Console.WriteLine(e.ToString());
            }
        }

        public static void obrisiIntervenciju(int id)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                Intervencija intervencija = s.Load<Intervencija>(id);

                s.Delete(intervencija);

                s.Flush();

                s.Close();
                
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }
        #endregion


        #region Smena


        public static List<SmenaView> vratiSmene()
        {
            List<SmenaView> smene = new List<SmenaView>();
            ISession s = DataLayer.GetSession();
            try
            {
                IEnumerable<Smena> sm = s.Query<Smena>();

                foreach (Smena p in sm)
                {
                    smene.Add(new SmenaView(p));
                }
                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }

            return smene;
        }

        public static List<StomatologView> vratiSveStomatologeIzSmene(int id)
        {
            List<StomatologView> stomatolozi = new List<StomatologView>();
            try
            {
                ISession s = DataLayer.GetSession();
                Smena smena = s.Load<Smena>(id);

                foreach (Stomatolog stomatolog in smena.StomatoloziIzSmene)
                {
                    stomatolozi.Add(new StomatologView(stomatolog));
                }

                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return stomatolozi;
        }

        public static SmenaView VratiSmenu(int id)
        {
           SmenaView smena = new SmenaView();

            try
            {
                ISession s = DataLayer.GetSession();
                Smena sm = s.Load<Smena>(id);

                smena = new SmenaView(sm);
                s.Close();
            }
            catch(Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return smena;
        }

        


        #endregion

        #region Stomatolog

        public static StomatologView vratiStomatologa(string jmbg)
        {
            StomatologView sb = new StomatologView();

            try
            {
                ISession s = DataLayer.GetSession();

                Stomatolog stomatolog = s.Load<Stomatolog>(jmbg);
                
                //sb.Jmbg = stomatolog.Jmbg;
                //sb.Ime = stomatolog.Ime;
                //sb.Prezime = stomatolog.Prezime;
                //sb.IDSmene = stomatolog.IDSmene;
                //sb.NazivBolnice = stomatolog.NazivBolnice;
                //sb.GodineRadnogStaza = stomatolog.GodineRadnogStaza;

                sb = new StomatologView(stomatolog); 

                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return sb;
        }

        public static StomatologView GetStomatolog(string jmbg)
        {
            StomatologView sb = new StomatologView();

            try
            {
                ISession s = DataLayer.GetSession();

                Stomatolog stomatolog = s.Load<Stomatolog>(jmbg);

                sb.Jmbg = stomatolog.Jmbg;
                sb.Ime = stomatolog.Ime;
                sb.Prezime = stomatolog.Prezime;
                sb.IDSmene = stomatolog.IDSmene;
                sb.NazivBolnice = stomatolog.NazivBolnice;
                sb.GodineRadnogStaza = stomatolog.GodineRadnogStaza;



                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return sb;
        }


        public static void DodajStomatologa(StomatologView st)
        {
            try
            {
                ISession s = DataLayer.GetSession();


                Osoblje lk = s.Get<Osoblje>(st.Jmbg);
                Pacijenti p = s.Get<Pacijenti>(st.Jmbg);
                if (lk != null || p != null)
                {
                    throw new Exception("JMBG nije validan");
                }


                Stomatolog stomatolog = new Stomatolog
                {
                    Jmbg = st.Jmbg,
                    Ime = st.Ime,
                    Prezime = st.Prezime,
                    NazivBolnice = st.NazivBolnice,
                    GodineRadnogStaza = st.GodineRadnogStaza,
                    IDSmene = st.IDSmene
                };

                stomatolog.RadiUBolnici = s.Load<Bolnica>(stomatolog.NazivBolnice);


                s.Save(stomatolog);
                s.Flush();
                s.Close();
            }
            catch(Exception e) 
            {
                Console.WriteLine(e.Message);
            }
        }

        public static void ObrisiStomatologa(string jmbg)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                Stomatolog p = s.Load<Stomatolog>(jmbg);

                s.Delete(p);
                s.Flush();

                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

        public static void PromeniSmenuStomatologu(string jmbg, int smena)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                Stomatolog test = s.Get<Stomatolog>(jmbg);
                if(test == null)
                {
                    throw new Exception("Nevalidan jmbg");
                }

                Stomatolog stomatolog = s.Load<Stomatolog>(jmbg);

                stomatolog.IDSmene = smena;

                s.SaveOrUpdate(stomatolog);
                s.Flush();



                s.Close();
            }
            catch(Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }



        public static List<StomatologView> vratiStomatologe()
        {
            List<StomatologView> stomatolozi = new List<StomatologView>();

            try
            {
                ISession s = DataLayer.GetSession();
                IEnumerable<Stomatolog> st = s.Query<Stomatolog>();
                foreach (Stomatolog pom in st)
                {
                    stomatolozi.Add(new StomatologView(pom));
                }
                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return stomatolozi;
        }

        public static List<PacijentiAmbulantaView> vratiPacijenteAmbulantaOdStomatologa(string id)
        {
            List<PacijentiAmbulantaView> pacijenti = new List<PacijentiAmbulantaView>();
            try
            {
                ISession s = DataLayer.GetSession();
                Stomatolog stomatolog = s.Load<Stomatolog>(id);
                IEnumerable<PacijentAmbulanta> p = s.Query<PacijentAmbulanta>();

                foreach (PacijentAmbulanta pom in p)
                {
                    if (pom.Stomatolog != null && pom.JMBGStomatologa == stomatolog.Jmbg)
                    {
                        pacijenti.Add(new PacijentiAmbulantaView(pom));
                    }
                }
                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return pacijenti;
        }










        #endregion


        #region Higijenicar

        public static HigijenicarView VratiHigijenicara(string jmbg)
        {
            HigijenicarView sb = new HigijenicarView();

            try
            {
                ISession s = DataLayer.GetSession();

                Higijenicar hig = s.Load<Higijenicar>(jmbg);
                //sb.Jmbg = hig.Jmbg;
                //sb.Ime = hig.Ime;
                //sb.Prezime = hig.Prezime;
                //sb.NazivBolnice = hig.NazivBolnice;
                //sb.SifraOdeljenja = hig.SifraOdeljenja;

                sb = new HigijenicarView(hig);

                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return sb;
        }

        public static List<HigijenicarView> VratiSveHigijenicare()
        {
            List<HigijenicarView> higijenicari = new List<HigijenicarView>();

            try
            {
                ISession s = DataLayer.GetSession();
                IEnumerable<Higijenicar> h = s.Query<Higijenicar>();

                foreach (Higijenicar pom in h)
                {
                    higijenicari.Add(new HigijenicarView(pom));
                }

                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return higijenicari;
        }

        public static void IzmeniHigijenicara(string id, string sifraOdeljenja)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                Higijenicar test1 = s.Get<Higijenicar>(id);
                if(test1 == null)
                {
                    throw new Exception("Ne postoji uneti higijenicar");
                }
                Odeljenje test2 = s.Get<Odeljenje>(sifraOdeljenja);
                if(test2 == null)
                {
                    throw new Exception("Nevalidno odeljenje");
                }


                Higijenicar higijenicar = s.Load<Higijenicar>(id);
                Odeljenje odeljenje = s.Load<Odeljenje>(sifraOdeljenja);

                higijenicar.SifraOdeljenja = sifraOdeljenja;
                higijenicar.Odeljenje = odeljenje;


                s.SaveOrUpdate(higijenicar);
                s.Flush();

               

                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

        public static void dodajHigijenicara(HigijenicarView st)
        {
            try
            {
                ISession s = DataLayer.GetSession();
                {

                    Odeljenje odeljenje = s.Load<Odeljenje>(st.SifraOdeljenja);


                    Pacijenti p = s.Get<Pacijenti>(st.Jmbg);
                    Osoblje os = s.Get<Osoblje>(st.Jmbg);

                    if (os != null || p != null)
                    {
                        throw new Exception("Vec postoji neko sa zadatim JMBGOM");
                    }

                    Higijenicar higijenicar = new Higijenicar
                    {
                        Jmbg = st.Jmbg,
                        Ime = st.Ime,
                        Prezime = st.Prezime,
                        NazivBolnice = st.NazivBolnice,
                        SifraOdeljenja = st.SifraOdeljenja,
                        Odeljenje = odeljenje
                    };

                    s.Save(higijenicar);
                    s.Flush();
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

        public static void ObrisiHigijenicara(string jmbg)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                Higijenicar p = s.Load<Higijenicar>(jmbg);

                s.Delete(p);
                s.Flush();

                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }




        #endregion


        #region Lekar Opste Prakse


        public static List<LekarOpstePrakseView> vratiLekareOpstePrakse()
        {
            List<LekarOpstePrakseView> lekari = new List<LekarOpstePrakseView>();

            try
            {
                ISession s = DataLayer.GetSession();

                IEnumerable<LekarOpstePrakse> podaci = s.Query<LekarOpstePrakse>();
                foreach (LekarOpstePrakse l in podaci)
                {
                    lekari.Add(new LekarOpstePrakseView(l));
                }
                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return lekari;
        }

        public static LekarOpstePrakseView vratiLekaraOpstePrakse(string id)
        {
            LekarOpstePrakseView lekar = new LekarOpstePrakseView();
            try
            {
                ISession s = DataLayer.GetSession();
                LekarOpstePrakse lp = s.Load<LekarOpstePrakse>(id);

                //lekar.Jmbg = lp.Jmbg;
                //lekar.Ime = lp.Ime;
                //lekar.Prezime = lp.Prezime;
                //lekar.BrojOrdinacije = lp.BrojOrdinacije;
                //lekar.GodineRadnogStaza = lp.GodineRadnogStaza;
                //lekar.NazivBolnice = lp.NazivBolnice;

                lekar = new LekarOpstePrakseView(lp);

            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }

            return lekar;
        }

        public static LekarOpstePrakseView GetLekarOpstePrakse(string jmbg)
        {
            LekarOpstePrakseView sb = new LekarOpstePrakseView();

            try
            {
                ISession s = DataLayer.GetSession();

                LekarOpstePrakse lekar = s.Load<LekarOpstePrakse>(jmbg);

                sb.Jmbg = lekar.Jmbg;
                sb.Ime = lekar.Ime;
                sb.Prezime = lekar.Prezime;
                sb.NazivBolnice = lekar.NazivBolnice;
                sb.GodineRadnogStaza = lekar.GodineRadnogStaza;
                sb.BrojOrdinacije = lekar.BrojOrdinacije;



                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return sb;
        }

        public static void obrisiLekaraOpstePrakse(string id)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                MedicinskoOsoblje p = s.Load<MedicinskoOsoblje>(id);

                s.Delete(p);
                s.Flush();

                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

        public static void dodajLekaraOpstePrakse(LekarOpstePrakseView o)
        {
            try
            {
                ISession s = DataLayer.GetSession();


                Osoblje lk = s.Get<Osoblje>(o.Jmbg);
                Pacijenti p = s.Get<Pacijenti>(o.Jmbg);
                if (lk != null || p != null)
                {
                    throw new Exception("JMBG nije validan");
                }


                LekarOpstePrakse lekar = new LekarOpstePrakse
                {
                    Jmbg = o.Jmbg,
                    Ime = o.Ime,
                    Prezime = o.Prezime,
                    NazivBolnice = o.NazivBolnice,
                    BrojOrdinacije = o.BrojOrdinacije,
                    GodineRadnogStaza = o.GodineRadnogStaza
                };

                lekar.RadiUBolnici = s.Load<Bolnica>(lekar.NazivBolnice);

                
                s.Save(lekar);
                s.Flush();
                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

        public static void izmeniLekaraOpstePrakse(string jmbg, int brOrdinacije)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                LekarOpstePrakse test = s.Get<LekarOpstePrakse>(jmbg);
                if(test == null)
                {
                    throw new Exception("Nevalidan jmbg");
                }

                LekarOpstePrakse lekar = s.Load<LekarOpstePrakse>(jmbg);

                lekar.BrojOrdinacije = brOrdinacije;


                s.SaveOrUpdate(lekar);
                s.Flush();


                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }
        public static List<PacijentiView> vratiSvePacijenteJednogLekara(string id)
        {
            List<PacijentiView> pacijenti = new List<PacijentiView>();

            try
            {
                using (ISession s = DataLayer.GetSession())
                {
                    var pacijentiList = s.Query<Pacijenti>()
                                          .Where(p => p.LekarOpstePrakse.Jmbg == id)
                                          .ToList();

                    foreach (var pacijent in pacijentiList)
            {
                        pacijenti.Add(new PacijentiView(pacijent));
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }

            return pacijenti;
        }





        #endregion

        #region Lekar Specijalista

        public static LekarSpecijalistaView VratiLekaraSpecijalistu(string jmbg)
        {
            LekarSpecijalistaView lk = new LekarSpecijalistaView();
            try
            {
                ISession s = DataLayer.GetSession();

                LekarSpecijalista lekar = s.Load<LekarSpecijalista>(jmbg);

                lk = new LekarSpecijalistaView(lekar);

                s.Close();
            }
            catch(Exception e)
            {
                Console.WriteLine(e.Message);
            }

            return lk;
        }

        public static LekarSpecijalistaView GetLekarSpecijalista(string jmbg)
        {
            LekarSpecijalistaView sb = new LekarSpecijalistaView();

            try
            {
                ISession s = DataLayer.GetSession();

                LekarSpecijalista lekar = s.Load<LekarSpecijalista>(jmbg);

                sb.Jmbg = lekar.Jmbg;
                sb.Ime = lekar.Ime;
                sb.Prezime = lekar.Prezime;
                sb.NazivBolnice = lekar.NazivBolnice;
                sb.GodineRadnogStaza = lekar.GodineRadnogStaza;
                sb.Specijalnost = lekar.Specijalnost;



                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return sb;
        }

        public static List<LekarSpecijalistaView> VratiLekareSpecijaliste()
        {
            List<LekarSpecijalistaView> lekari = new List<LekarSpecijalistaView>();

            try
            {
                ISession s = DataLayer.GetSession();

                IEnumerable<LekarSpecijalista> podaci = s.Query<LekarSpecijalista>();

                foreach(LekarSpecijalista pom in podaci)
                {
                    lekari.Add(new LekarSpecijalistaView(pom));
                }

                s.Close();
            }
            catch(Exception e)
            {
                Console.WriteLine(e.Message);
            }

            return lekari;
        }

        public static List<OdeljenjeView> vratiSvaOdeljenjaLekaraSpecijaliste(string id)
        {
            List<OdeljenjeView> odeljenja = new List<OdeljenjeView>();
            try
            {
                ISession s = DataLayer.GetSession();
                LekarSpecijalista lekar = s.Load<LekarSpecijalista>(id);
                IEnumerable<Odeljenje> p = s.Query<Odeljenje>();

                foreach (Odeljenje pom in p)
                {
                    if (pom.ImaLekare == lekar)
                    {
                        odeljenja.Add(new OdeljenjeView(pom));
                    }
                }
                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return odeljenja;
        }

        public static List<OdeljenjeView> GetSvaOdeljenjaLekaraSpecijaliste(string id)
        {
            List<OdeljenjeView> odeljenja = new List<OdeljenjeView>();
            try
            {
                ISession s = DataLayer.GetSession();
                LekarSpecijalista lekar = s.Load<LekarSpecijalista>(id);
                IEnumerable<Odeljenje> p = s.Query<Odeljenje>();

                foreach (Odeljenje pom in p)
                {
                    if (pom.ImaLekare == lekar)
                    {
                        odeljenja.Add(new OdeljenjeView(pom.Sifra, pom.Tip,pom.DatumIzgradnje,pom.NazivBolnice,pom.JmbgHigijenicar,pom.JmbgSpecijalista));
                    }
                }
                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return odeljenja;
        }

        public static List<PacijentiStacionariView> vratiSvePacijenteLekaraSpecijaliste(string id)
        {
            List<PacijentiStacionariView> pacijenti = new List<PacijentiStacionariView>();
            try
            {
                ISession s = DataLayer.GetSession();
                LekarSpecijalista lekar = s.Load<LekarSpecijalista>(id);
                IEnumerable<PacijentStacionar> p = s.Query<PacijentStacionar>();

                foreach (PacijentStacionar pom in p)
                {
                    if (pom.LekariSpecijalisti != null && pom.LekariSpecijalisti.Jmbg == lekar.Jmbg)
                    {
                        pacijenti.Add(new PacijentiStacionariView(pom));
                    }
                }
                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
            }
            return pacijenti;
        }
        public static List<PacijentiStacionariView> GetSvePacijenteLekaraSpecijaliste(string id)
        {
            List<PacijentiStacionariView> pacijenti = new List<PacijentiStacionariView>();
            try
            {
                ISession s = DataLayer.GetSession();
                LekarSpecijalista lekar = s.Load<LekarSpecijalista>(id);
                IEnumerable<PacijentStacionar> p = s.Query<PacijentStacionar>();

                foreach (PacijentStacionar pom in p)
                {
                    if (pom.LekariSpecijalisti != null && pom.LekariSpecijalisti.Jmbg == lekar.Jmbg)
                    {
                        pacijenti.Add(new PacijentiStacionariView(pom.Jmbg,pom.Ime,pom.Prezime,pom.DatumPrijema,pom.DatumOtpusta,pom.SifraOdeljenja,pom.JmbgLekarOpstePrakse,pom.JMBGLekaraSpecijaliste));
                    }
                }
                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
            }
            return pacijenti;
        }
        public static void dodajLekaraSpecijalistu(LekarSpecijalistaView o)
        {
            try
            {
                ISession s = DataLayer.GetSession();


                Osoblje lk = s.Get<Osoblje>(o.Jmbg);
                Pacijenti p = s.Get<Pacijenti>(o.Jmbg);
                if (lk != null || p != null)
                {
                    throw new Exception("JMBG nije validan");
                }


                LekarSpecijalista lekar = new LekarSpecijalista
                {
                    Jmbg = o.Jmbg,
                    Ime = o.Ime,
                    Prezime = o.Prezime,
                    NazivBolnice = o.NazivBolnice,
                    Specijalnost = o.Specijalnost,
                    GodineRadnogStaza = o.GodineRadnogStaza
                };

                lekar.RadiUBolnici = s.Load<Bolnica>(lekar.NazivBolnice);
                s.Save(lekar);
                s.Flush();
                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
            }
        }

        public static void obrisiLekaraSpecijalistu(string id)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                LekarSpecijalista lekar = s.Load<LekarSpecijalista>(id);

                s.Delete(lekar);

                s.Flush();

                s.Close();

            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

        public static void PromeniSpecijalnost(string jmbg, string specijalnost)
        {
            ISession s = DataLayer.GetSession();

            LekarSpecijalista test = s.Get<LekarSpecijalista>(jmbg);

            if (test == null)
            {
                throw new Exception("Nevalidan JMBG");
            }

            LekarSpecijalista lekar = s.Load<LekarSpecijalista>(jmbg);

            lekar.Specijalnost = specijalnost;

            s.SaveOrUpdate(lekar);
            s.Flush();

            s.Close();
        }

        #endregion



        #region Tehnicko Osoblje

        public static List<TehnickoOsobljeView> vratiSvaTehnickaOsoblja()
        {
            List<TehnickoOsobljeView> osoblja = new List<TehnickoOsobljeView>();

            try
            {
                ISession s = DataLayer.GetSession();

                IEnumerable<TehnickoOsoblje> podaci = s.Query<TehnickoOsoblje>();

                foreach (TehnickoOsoblje o in podaci)
                {
                    osoblja.Add(new TehnickoOsobljeView(o));
                }
                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return osoblja;
        }

        public static TehnickoOsobljeView vratiTehnickoOsoblje(string jmbg)
        {
            TehnickoOsobljeView osoblje = new TehnickoOsobljeView();
            try
            {
                ISession s = DataLayer.GetSession();

                TehnickoOsoblje o = s.Load<TehnickoOsoblje>(jmbg);

                //osoblje.Jmbg = o.Jmbg;
                //osoblje.Ime = o.Ime;
                //osoblje.Prezime = o.Prezime;
                //osoblje.Struka = o.Struka;
                //osoblje.NazivBolnice = o.NazivBolnice;

                osoblje = new TehnickoOsobljeView(o);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return osoblje;
        }

        public static TehnickoOsobljeView GetTehnickoOsoblje(string jmbg)
        {
            TehnickoOsobljeView sb = new TehnickoOsobljeView();

            try
            {
                ISession s = DataLayer.GetSession();

                TehnickoOsoblje osoblje = s.Load<TehnickoOsoblje>(jmbg);

                sb.Jmbg = osoblje.Jmbg;
                sb.Ime = osoblje.Ime;
                sb.Prezime = osoblje.Prezime;
                sb.NazivBolnice = osoblje.NazivBolnice;
                sb.Struka = osoblje.Struka;

                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return sb;
        }

        public static List<StomatoloskeStoliceView> vratiStomStoliceTehnickogOsoblja(string jmbg)
        {
            List<StomatoloskeStoliceView> stolice = new List<StomatoloskeStoliceView>();

            try
            {
                ISession s = DataLayer.GetSession();
                TehnickoOsoblje osoblje = s.Load<TehnickoOsoblje>(jmbg);

                IEnumerable<StomatoloskaStolica> st = s.Query<StomatoloskaStolica>();

                foreach (StomatoloskaStolica p in st)
                {
                    if (p.TehnickoOsoblje.Jmbg == osoblje.Jmbg)
                    {
                        stolice.Add(new StomatoloskeStoliceView(p));
                    }
                }
                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return stolice;
        }

        public static void izmeniTehnickoOsoblje(string id, string struka)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                TehnickoOsoblje test = s.Get<TehnickoOsoblje>(id);

                if(test == null)
                {
                    throw new Exception("Nevalidan JMBG");
                }

                TehnickoOsoblje osoblje = s.Load<TehnickoOsoblje>(id);

                osoblje.Struka = struka;

                s.SaveOrUpdate(osoblje);
                s.Flush();

                s.Close();

            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

        public static void dodajTehnickoOsoblje(TehnickoOsobljeView o)
        {
            try
            {
                ISession s = DataLayer.GetSession();


                Osoblje lk = s.Get<Osoblje>(o.Jmbg);
                Pacijenti p = s.Get<Pacijenti>(o.Jmbg);
                if (lk != null || p != null)
                {
                    throw new Exception("JMBG nije validan");
                }


                TehnickoOsoblje tehnickoOsoblje = new TehnickoOsoblje
                {
                    Jmbg = o.Jmbg,
                    NazivBolnice = o.NazivBolnice,
                    Ime = o.Ime,
                    Prezime = o.Prezime,
                    Struka = o.Struka
                };

                tehnickoOsoblje.RadiUBolnici = s.Load<Bolnica>(tehnickoOsoblje.NazivBolnice);
                s.Save(tehnickoOsoblje);
                s.Flush();
                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

        public static void obrisiTehnickoOsoblje(string id)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                TehnickoOsoblje t = s.Load<TehnickoOsoblje>(id);

                s.Delete(t);

                s.Flush();

                s.Close();

            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }

        }


        #endregion



        #region Stomatoloska Stolica


        public static StomatoloskeStoliceView vratiStomatoloskuStolicu(int id)
        {
            StomatoloskeStoliceView st = new StomatoloskeStoliceView();
            try
            {
                ISession s = DataLayer.GetSession();
                StomatoloskaStolica stolica = s.Load<StomatoloskaStolica>(id);

                //st.ID = stolica.ID;
                //st.Proizvodjac = stolica.Proizvodjac;
                //st.DatumProizvodnje = stolica.DatumProizvodnje;
                //st.JMBGTehnickogOsoblja = stolica.JMBGTehnickogOsoblja;
                //st.JMBGStomatologa = stolica.JMBGStomatologa;

                st = new StomatoloskeStoliceView(stolica);


            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return st;
        }

        public static List<StomatoloskeStoliceView> vratiStomatoloskeStolice()
        {
            List<StomatoloskeStoliceView> stolice = new List<StomatoloskeStoliceView>();
            try
            {
                ISession s = DataLayer.GetSession();
                IEnumerable<StomatoloskaStolica> podaci = s.Query<StomatoloskaStolica>();

                foreach (StomatoloskaStolica st in podaci)
                {
                    StomatoloskeStoliceView pom = new StomatoloskeStoliceView(st);
                    stolice.Add(pom);
                }
                s.Close();
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return stolice;
        }

        public static StomatoloskeStoliceView GetStomatoloskaStolica(string jmbg)
        {
            StomatoloskeStoliceView st = null;

            try
            {
                ISession s = DataLayer.GetSession();

                StomatoloskaStolica stolica = s.Query<StomatoloskaStolica>()
                                               .FirstOrDefault(st => st.JMBGStomatologa == jmbg);

                if (stolica != null)
                {
                    st = new StomatoloskeStoliceView
                    {
                        Proizvodjac = stolica.Proizvodjac,
                        ID = stolica.ID,
                        DatumProizvodnje = stolica.DatumProizvodnje,
                        JMBGStomatologa = stolica.JMBGStomatologa,
                        TehnickoOsoblje = GetTehnickoOsoblje(stolica.JMBGTehnickogOsoblja)
                    };
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            return st;
        }


        public static void dodajStomatoloskuStolicu(StomatoloskeStoliceView st)
        {
            try
            {
                ISession s = DataLayer.GetSession();
                {
                    
                    Stomatolog stomatolog = s.Get<Stomatolog>(st.JMBGStomatologa);
                    if (stomatolog == null)
                    {
                        throw new Exception($"Stomatolog sa JMBG {st.JMBGStomatologa} ne postoji.");
                    }

                    
                    TehnickoOsoblje tehnickoOsoblje = s.Get<TehnickoOsoblje>(st.JMBGTehnickogOsoblja);
                    if (tehnickoOsoblje == null)
                    {
                        throw new Exception($"Tehničko osoblje sa JMBG {st.JMBGTehnickogOsoblja} ne postoji.");
                    }

                    StomatoloskaStolica stt = s.Get<StomatoloskaStolica>(st.ID);
                    if (stt != null)
                    {
                        throw new Exception("Vec postoji stomatoloska stolica sa zadatim ID-em");
                        
                    }
                    Stomatolog st1 = s.Load<Stomatolog>(st.JMBGStomatologa);
                    TehnickoOsoblje th1 = s.Load<TehnickoOsoblje>(st.JMBGTehnickogOsoblja);
                    
                    StomatoloskaStolica stolica = new StomatoloskaStolica
                    {
                        Proizvodjac = st.Proizvodjac,
                        DatumProizvodnje = st.DatumProizvodnje,
                        Stomatolog = st1,
                        JMBGTehnickogOsoblja = st.JMBGTehnickogOsoblja,
                        JMBGStomatologa = st.JMBGStomatologa,
                        TehnickoOsoblje = th1,
                        ID = st.ID
                    };

                    
                    s.Save(stolica);
                    s.Flush();
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }


        public static void obrisiStomatoloskuStolicu(int id)
        {
            try
            {
                ISession s = DataLayer.GetSession();

                StomatoloskaStolica o = s.Load<StomatoloskaStolica>(id);

                s.Delete(o);

                s.Flush();

                s.Close();

            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

        public static void izmeniOsobljeStomStolice(int id, string jmbgStomatologa, string jmbgTehnickogOsoblja)
        {
            try
            {
                ISession s = DataLayer.GetSession();
                StomatoloskaStolica testSt = s.Get<StomatoloskaStolica>(id);
                TehnickoOsoblje testTh = s.Get<TehnickoOsoblje>(jmbgTehnickogOsoblja);
                Stomatolog testS = s.Get<Stomatolog>(jmbgStomatologa);


                if (testTh == null || testSt == null || testS == null)
                {
                    throw new Exception("Podaci nisu validni");
                }

                StomatoloskaStolica stolica = s.Load<StomatoloskaStolica>(id);
                Stomatolog stomatolog = s.Load<Stomatolog>(jmbgStomatologa);
                TehnickoOsoblje osoblje = s.Load<TehnickoOsoblje>(jmbgTehnickogOsoblja);

                stolica.Stomatolog = stomatolog;
                stolica.TehnickoOsoblje = osoblje;
                stolica.JMBGStomatologa = jmbgStomatologa;
                stolica.JMBGTehnickogOsoblja = jmbgTehnickogOsoblja;
                

                s.SaveOrUpdate(stolica);
                s.Flush();

                s.Close();
            }
            catch (Exception e)
            {
               Console.WriteLine(e.ToString());
            }
        }

        #endregion


    }
}
