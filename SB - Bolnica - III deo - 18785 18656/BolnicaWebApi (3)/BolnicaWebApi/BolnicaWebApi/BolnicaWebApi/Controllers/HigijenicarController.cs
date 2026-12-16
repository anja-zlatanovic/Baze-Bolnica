using DataBaseAccess;
using DataBaseAccess.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace BolnicaWebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class HigijenicarController : ControllerBase
    {
        [HttpGet]
        [Route("VratiSveHigijenicare")]

        public IActionResult VratiSveHigijenicare()
        {
            try
            {
                return Ok(DataProvider.VratiSveHigijenicare());
            }
            catch(Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet]
        [Route("VratiHigijenicara/{jmbg}")]

        public IActionResult VratiHigijenicara(string jmbg)
        {
            try
            {
                if(string.IsNullOrEmpty(jmbg))
                {
                    throw new Exception("Morate uneti Jmbg");
                }

                return Ok(DataProvider.VratiHigijenicara(jmbg));
            }
            catch(Exception e )
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("DodajHigijenicara")]

        public IActionResult DodajHigijenicara([FromBody] HigijenicarView hig)
        {
            try
            {
                DataProvider.dodajHigijenicara(hig);

                return Ok($"Uspesno ste dodali higijenicara {hig.Ime} {hig.Prezime}");
            }
            catch(Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPut]
        [Route("PromeniOdeljenjeHigijenicara/{jmbg}/{sifraOdeljenja}")]

        public IActionResult IzmeniHigijenicara(string jmbg, string sifraOdeljenja)
        {
            try
            {
                if(string.IsNullOrEmpty(jmbg) || string.IsNullOrEmpty(sifraOdeljenja))
                {
                    throw new Exception("Morate uneti sva polja");
                }

                DataProvider.IzmeniHigijenicara(jmbg, sifraOdeljenja);

                return Ok("Uspesno ste izmenili odeljenje higijenicaru!");
            }
            catch(Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpDelete]
        [Route("ObrisiHigijenicara/{jmbg}")]

        public IActionResult ObrisiHigijenicara(string jmbg)
        {
            try
            {
                if (string.IsNullOrEmpty(jmbg))
                {
                    throw new Exception("Popunite sva polja");
                }


                DataProvider.ObrisiHigijenicara(jmbg);
                return Ok($"Uspesno ste obrisali higijenicara sa JMBG-om: {jmbg}");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }



    }
}
