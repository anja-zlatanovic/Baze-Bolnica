using DataBaseAccess;
using DataBaseAccess.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace BolnicaWebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TehnickoOsobljeController : ControllerBase
    {
        [HttpGet]
        [Route("VratiSvaTehnickaOsoblja")]

        public IActionResult VratiSvaTehnickaOsoblja()
        {
            try
            {
                return Ok(DataProvider.vratiSvaTehnickaOsoblja());
            }
            catch(Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet]
        [Route("VratiTehnickoOsoblje/{jmbg}")]

        public IActionResult VratiTehnickoOsoblje(string jmbg)
        {
            try
            {
                if(string.IsNullOrEmpty(jmbg))
                {
                    return BadRequest("Morate popuniti polja");
                }

                return Ok(DataProvider.vratiTehnickoOsoblje(jmbg));

            }
            catch(Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("DodajTehnickoOsoblje")]

        public IActionResult DodajTehnickoOsoblje([FromBody] TehnickoOsobljeView osoblje)
        {
            try
            {
                DataProvider.dodajTehnickoOsoblje(osoblje);
                return Ok($"Uspesno ste dodali tehnicko osoblje: {osoblje.Ime} {osoblje.Prezime}");
            }
            catch(Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPut]
        [Route("IzmeniStrukuOsoblja/{jmbg}/{struka}")]

        public IActionResult IzmeniTehnickoOsoblje(string jmbg, string struka)
        {
            try
            {
                DataProvider.izmeniTehnickoOsoblje(jmbg, struka);

                return Ok("Uspesno ste izmenili tehnicko osoblje");
            }
            catch(Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpDelete]
        [Route("ObrisiTehnickoOsoblje/{jmbg}")]

        public IActionResult ObrisiTehnickoOsoblje(string jmbg)
        {
            try
            {
                if (string.IsNullOrEmpty(jmbg))
                {
                    return BadRequest("Morate uneti JMBG");
                }

                DataProvider.obrisiTehnickoOsoblje(jmbg);

                return Ok("Uspesno ste obrisali tehnicko osoblje sa JMBG-om: " + jmbg);
            }
            catch(Exception e)
            {
                return BadRequest(e.Message);
            }
            


        }


    }
}
