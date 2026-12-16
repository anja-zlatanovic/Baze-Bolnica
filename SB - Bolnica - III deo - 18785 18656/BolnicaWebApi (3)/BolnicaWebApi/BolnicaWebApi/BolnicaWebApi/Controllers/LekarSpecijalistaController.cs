using DataBaseAccess;
using DataBaseAccess.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace BolnicaWebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class LekarSpecijalistaController : ControllerBase
    {
        [HttpGet]
        [Route("VratiSveLekareSpecijaliste")]

        public IActionResult VratiSveLekareSpecijaliste()
        {
            try
            {
                return Ok(DataProvider.VratiLekareSpecijaliste());
            }
            catch(Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet]
        [Route("VratiLekaraSpecijalistu/{jmbg}")]

        public IActionResult VratiLekaraSpecijalistu(string jmbg)
        {
            try
            {
                return Ok(DataProvider.VratiLekaraSpecijalistu(jmbg));
            }
            catch(Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet]
        [Route("VratiOdeljenjaZaKojeJeZaduzenLekarSpecijalista/{jmbg}")]

        public IActionResult VratiOdeljenjaLekara(string jmbg)
        {
            try
            {
                return Ok(DataProvider.vratiSvaOdeljenjaLekaraSpecijaliste(jmbg));
            }
            catch(Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet]
        [Route("VratiPacijenteZaKojeJeZaduzenLekarSpecijalista/{jmbg}")]

        public IActionResult VratiPacijenteLekaraSpecijaliste(string jmbg)
        {
            try
            {
                return Ok(DataProvider.vratiSvePacijenteLekaraSpecijaliste(jmbg));
            }
            catch(Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("DodajLekaraSpecijalistu")]

        public IActionResult DodajLekaraSpecijalistu([FromBody] LekarSpecijalistaView lekar)
        {
            try
            {
                DataProvider.dodajLekaraSpecijalistu(lekar);
                return Ok($"Uspesno ste dodali lekara specijalistu {lekar.Ime} {lekar.Prezime}");
            }
            catch(Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPut]
        [Route("IzmeniSpecijalnostLekaru/{jmbg}/{specijalnost}")]

        public IActionResult IzmeniSpecijalnost(string jmbg, string specijalnost)
        {
            try
            {
                if(string.IsNullOrEmpty(jmbg) || string.IsNullOrEmpty(specijalnost))
                {
                    return BadRequest("Morate popuniti sve podatke");
                }

                DataProvider.PromeniSpecijalnost(jmbg, specijalnost);
                return Ok("Uspesno ste promenili podatke o lekaru specijalisti");
            }
            catch(Exception e)
            {
              return BadRequest(e.Message);
            }
        }


        [HttpDelete]
        [Route("ObrisiLekaraSpecijalistu/{jmbg}")]

        public IActionResult ObrisiLekara(string jmbg)
        {
            try
            {
                if(string.IsNullOrEmpty(jmbg))
                {
                    return BadRequest("Morate uneti sve podatke");
                }
                DataProvider.obrisiLekaraSpecijalistu(jmbg);

                return Ok("Uspesno ste obrisali lekara specijalistu: " + jmbg);
            }
            catch(Exception e)
            {
                return BadRequest(e.Message);
            }
        }

    }
}
