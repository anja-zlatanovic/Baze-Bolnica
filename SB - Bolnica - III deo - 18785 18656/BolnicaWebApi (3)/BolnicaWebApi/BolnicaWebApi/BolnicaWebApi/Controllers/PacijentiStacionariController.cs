using DataBaseAccess;
using DataBaseAccess.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace BolnicaWebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PacijentiStacionariController : ControllerBase
    {

        [HttpGet]
        [Route("VratiSvePacijenteStacionare")]
        
        public IActionResult VratiSvePacijenteStacionare()
        {
            try
            {
                return Ok(DataProvider.vratiSvePacijenteStacionare());
            }
            catch(Exception e)
            {
                return BadRequest(e.Message);
            } 
            
        }

        [HttpGet]
        [Route("VratiPacijentaStacionara/{jmbg}")]

        public IActionResult VratiPacijentaStacionara(string jmbg)
        {
            try
            {
                return Ok(DataProvider.vratiPacijentaStacionara(jmbg));
            }
            catch(Exception e)
            {
                return BadRequest(e.Message);
            }
        }


        [HttpPost]
        [Route("DodajPacijentaStacionara")]

        public IActionResult DodajPacijenta([FromBody] PacijentiStacionariView pacijent)
        {
            try
            {
                DataProvider.dodajPacijentaStacionara(pacijent);
                return Ok($"Uspesno ste dodali pacijenta stacionara: {pacijent.Ime} {pacijent.Prezime}");
            }
            catch(Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpDelete]
        [Route("ObrisiPacijentaStacionara/{jmbg}")]

        public IActionResult ObrisiPacijentaStacionara(string jmbg)
        {
            try
            {
                DataProvider.obrisiPacijentaStacionara(jmbg);
                return Ok("Uspesno ste obrisali pacijenta stacionara sa JMBG-OM: " + jmbg);
            }
            catch(Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPut]
        [Route("PromeniOdeljenjePacijentaStacionara/{JMBG}/{SifraOdeljenja}")]

        public IActionResult IzmeniOdeljenjePacijenta(string JMBG, string SifraOdeljenja)
        {
            try
            {
                if (string.IsNullOrEmpty(JMBG) ||
                string.IsNullOrEmpty(SifraOdeljenja))
                {
                    return BadRequest("Morate popuniti sva polja");
                }
                DataProvider.PromeniOdeljenjePacijentaStacionara(JMBG, SifraOdeljenja);
                return Ok("Uspesno ste azurirali podatke o pacijentu stacionaru: " +  JMBG);


            }
            catch(Exception e)
            {
                return BadRequest(e.Message);
            }
            
        }
        
    }
}

