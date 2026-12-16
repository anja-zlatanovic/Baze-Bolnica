using DataBaseAccess;
using DataBaseAccess.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace BolnicaWebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class StomatoloskaStolicaController : ControllerBase
    {
        [HttpGet]
        [Route("VratiSveStomatoloskeStolice")]

        public IActionResult VratiStolice()
        {
            try
            {
                return Ok(DataProvider.vratiStomatoloskeStolice());
            }
            catch(Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet]
        [Route("VratiStomatoloskuStolicu/{ID}")]

        public IActionResult VratiStomatoloskuStolicu(int ID)
        {
            try
            {
                return Ok(DataProvider.vratiStomatoloskuStolicu(ID));
            }
            catch(Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [Route("DodajStomatoloskuStolicu")]
        [HttpPost]

        public IActionResult DodajStomStolicu([FromBody] StomatoloskeStoliceView stolica)
        {
            try
            {
                DataProvider.dodajStomatoloskuStolicu(stolica);
                return Ok($"Uspesno ste dodali stomatolosku stolicu: {stolica.Proizvodjac} sa ID-em: {stolica.ID}" );
            }
            catch(Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [Route("IzmeniOsobljeStomatoloskeStolice/{ID}/{JMBGStomatologa}/{JMBGTehnickogOsoblja}")]
        [HttpPut]

        public IActionResult IzmeniStomStolicu(int ID, string JMBGStomatologa, string JMBGTehnickogOsoblja)
        {
            try
            {
                if( ID <= 0 ||
                    string.IsNullOrEmpty(JMBGStomatologa)||
                    string.IsNullOrEmpty(JMBGTehnickogOsoblja))
                {
                    return BadRequest("Morate popuniti sva polja");
                }

                DataProvider.izmeniOsobljeStomStolice(ID, JMBGStomatologa, JMBGTehnickogOsoblja);
                return Ok("Uspesno ste izmenili osoblje stomatoloske stolice");

            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [Route("ObrisiStomatoloskuStolicu/{ID}")]
        [HttpDelete]

        public IActionResult ObrisiStomStolicu(int ID)
        {
            try
            {
                DataProvider.obrisiStomatoloskuStolicu(ID);
                return Ok($"Uspesno ste obrisali stomatolosku stolicu ID: {ID}");
            }
            catch(Exception e)
            {
                return BadRequest(e.Message);
            }
        }



    }
}
