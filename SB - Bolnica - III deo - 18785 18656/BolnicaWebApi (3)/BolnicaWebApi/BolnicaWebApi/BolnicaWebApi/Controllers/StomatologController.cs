using DataBaseAccess;
using DataBaseAccess.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace BolnicaWebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class StomatologController : ControllerBase
    {

        [HttpGet]
        [Route("VratiStomatologe")]

        public IActionResult VratiStomatologe()
        {
            try
            {
                return Ok(DataProvider.vratiStomatologe());
            }
            catch(Exception e)
            {
                return BadRequest(e.Message);
            }
        }



        [HttpGet]
        [Route("VratiStomatologa/{jmbg}")]

        public IActionResult VratiStomatologa(string jmbg)
        {
            try
            {
                
                return Ok(DataProvider.vratiStomatologa(jmbg));
            }
            catch(Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("DodajStomatologa")]

        public IActionResult DodajStomatologa([FromBody] StomatologView stomatolog)
        {
            try
            {
                if (string.IsNullOrEmpty(stomatolog.Jmbg) ||
                    string.IsNullOrEmpty(stomatolog.Ime) ||
                    string.IsNullOrEmpty(stomatolog.Prezime) ||
                    string.IsNullOrEmpty(stomatolog.NazivBolnice) ||
                    stomatolog.GodineRadnogStaza < 1)
                {
                    return BadRequest("Nevalidni podaci");
                }
                DataProvider.DodajStomatologa(stomatolog);
                return Ok($"Uspesno ste dodali stomatologa: {stomatolog.Ime} {stomatolog.Prezime}");
            }
            catch(Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpDelete]
        [Route("ObrisiStomatologa/{JMBG}")]

        public IActionResult ObrisiStomatologa(string JMBG)
        {
            try
            {
                DataProvider.ObrisiStomatologa(JMBG);
                return Ok("Uspesno ste obrisali stomatologa " + JMBG);
            }
            catch(Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPut]
        [Route("PromeniSmenuStomatologu/{JMBG}/{idSmene}")]

        public IActionResult PromeniSmenuStomatologu(string JMBG, int idSmene)
        {
            try
            {
                if(string.IsNullOrEmpty(JMBG) ||
                    idSmene < 1 || idSmene > 3)
                {
                    return BadRequest("Nevalidni podaci");
                }

                DataProvider.PromeniSmenuStomatologu(JMBG, idSmene);
                return Ok("Uspesno ste promenili podatke o stomatologu");
            }
            catch(Exception e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}
