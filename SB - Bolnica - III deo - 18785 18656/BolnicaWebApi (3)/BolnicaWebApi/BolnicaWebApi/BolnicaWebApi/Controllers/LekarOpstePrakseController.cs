using DataBaseAccess;
using DataBaseAccess.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace BolnicaWebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class LekarOpstePrakseController : ControllerBase
    {
        [HttpGet]
        [Route("VratiSveLekareOpstePrakse")]

        public IActionResult VratiSveLekare()
        {
            try
            {
                return Ok(DataProvider.vratiLekareOpstePrakse());
            }
            catch(Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet]
        [Route("VratiLekaraOpstePrakse/{jmbg}")]

        public IActionResult VratiLekaraOpstePrakse(string jmbg)
        {
            try
            {
                return Ok(DataProvider.vratiLekaraOpstePrakse(jmbg));
            }
            catch(Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet]
        [Route("VratiPacijenteLekaraOpstePrakse/{jmbg}")]

        public IActionResult VratiPacijenteLekara(string jmbg)
        {
            try
            {
                return Ok(DataProvider.vratiSvePacijenteJednogLekara(jmbg));
            }
            catch(Exception e)
            {
                return BadRequest(e.Message);
            }
        }


        [HttpPost]
        [Route("DodajLekaraOpstePrakse")]

        public IActionResult DodajLekara([FromBody] LekarOpstePrakseView lekar)
        {
            try
            {
                DataProvider.dodajLekaraOpstePrakse(lekar);
                return Ok($"Uspesno ste dodali lekara: {lekar.Ime} {lekar.Prezime}");
            }
            catch(Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPut]
        [Route("IzmeniOrdinacijuLekara/{jmbg}/{brOrd}")]

        public IActionResult IzmeniPodatkeOLekaru(string jmbg, int brOrd)
        {
            try
            {
                if(string.IsNullOrEmpty(jmbg) || brOrd <= 0)
                {
                    return BadRequest("Nevalidni podaci");
                }

                DataProvider.izmeniLekaraOpstePrakse(jmbg, brOrd);

                return Ok("Uspesno ste izmenili podatke o lekaru opste prakse");
            }
            catch(Exception e )
            {
                return BadRequest(e.Message);
            }
        }

        [HttpDelete]
        [Route("ObrisiLekaraOpstePrakse/{jmbg}")]

        public IActionResult ObrisiLekara(string jmbg)
        {
            try
            {
                if(string.IsNullOrEmpty (jmbg))
                {
                    return BadRequest("Morate uneti JMBG lekara");
                }

                DataProvider.obrisiLekaraOpstePrakse(jmbg);
                return Ok($"Uspesno ste obrisali lekara opste prakse: " + jmbg);
            }
            catch(Exception e)
            {
                return BadRequest(e.Message);
            }
        }



    }
}
