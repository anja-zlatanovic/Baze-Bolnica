using DataBaseAccess;
using DataBaseAccess.DTOs;
using DataBaseAccess.Entiteti;
using Microsoft.AspNetCore.Mvc;

namespace BolnicaWebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PacijentiAmbulantaController : ControllerBase
    {
        [HttpGet]
        [Route("VratiSvePacijenteAmbulanta")]

        public IActionResult VratiPacijenteAmbulanta()
        {
            try
            {
                return Ok(DataProvider.vratiSvePacijenteAmbulanta());
            }
            catch (Exception e)
            {
                return BadRequest(e.ToString());
            }
        }

        [HttpGet]
        [Route("VratiPacijentaAmbulantu/{jmbg}")]

        public IActionResult VratiPacijentaAmbulantu(string jmbg)
        {
            try
            {
                return Ok(DataProvider.vratiPacijentaAmbulantu(jmbg));
            }
            catch (Exception e)
            {
                return BadRequest(e.ToString());
            }
        }

        [HttpPost]
        [Route("DodajPacijentaAmbulanta")]

        public IActionResult DodajPacijentaAmbulanta([FromBody] PacijentiAmbulantaView p)
        {
            try
            {
                if(p.Jmbg.Length != 13)
                {
                    throw new Exception("JMBG mora biti duzine 13");
                }
                DataProvider.dodajPacijentaAmbulantu(p);

                return Ok("Uspesno ste dodali pacijenta ambulantu");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPut]
        [Route("IzmeniPacijentaAmbulantu/{jmbg}/{adresa}/{jmbgLekara}/{jmbgStomatologa}")]

        public IActionResult IzmeniPodatkeOPacijentuAmbulanta(string jmbg, string adresa, string jmbgLekara, string jmbgStomatologa)
        {
            try
            {
                Console.WriteLine($"Prosleđen JMBG: {jmbg}, Adresa: {adresa}, JMBG Lekara: {jmbgLekara}, JMBG Stomatologa: {jmbgStomatologa}");

                PacijentiAmbulantaView pacijent = DataProvider.vratiPacijentaAmbulantu(jmbg);
                pacijent.Adresa = adresa;
                pacijent.JmbgLekarOpstePrakse = jmbgLekara;
                pacijent.JMBGStomatologa = jmbgStomatologa;

                DataProvider.izmeniPacijantaAmbulanta(pacijent);

                return Ok("Uspesno ste izmenili podatke o pacijentu ambulanti");
            }
            catch(Exception e)
            {
                return BadRequest(e.Message);
            }
            


        }

        [HttpDelete]
        [Route("ObrisiPacijentaAmbulantu/{jmbg}")]

        public IActionResult ObrisiPacijenta(string jmbg)
        {
            try
            {
                DataProvider.obrisiPacijentaAmbulanta(jmbg);
                return Ok("Uspesno ste obrisali pacijenta ambulantu " + jmbg);
            }
            catch(Exception e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}
