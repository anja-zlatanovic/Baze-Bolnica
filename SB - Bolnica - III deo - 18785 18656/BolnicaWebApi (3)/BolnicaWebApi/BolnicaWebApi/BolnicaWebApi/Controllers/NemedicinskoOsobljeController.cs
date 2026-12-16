using DataBaseAccess;
using Microsoft.AspNetCore.Mvc;

namespace BolnicaWebApi.Controllers
{

    [ApiController]
    [Route("[controller]")]
    public class NemedicinskoOsobljeController : ControllerBase
    {
        [HttpGet]
        [Route("VratiSvaNemedicinskaOsoblja")]

        public IActionResult VratiSvaOsoblja()
        {
            try
            {
                return Ok(DataProvider.vratiSvaNemedicinskaOsoblja());
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet]
        [Route("VratiNemedicinskoOsoblje/{JMBG}")]

        public IActionResult VratiOsoblje(string JMBG)
        {
            try
            {
                if (string.IsNullOrEmpty(JMBG))
                {
                    return BadRequest("Morate popuniti sva polja");
                }
                return Ok(DataProvider.VratiNemedicinskoOsoblje(JMBG));
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }


        [HttpDelete]
        [Route("ObrisiNemedicinskoOsoblje/{jmbg}")]

        public IActionResult ObrisiOsoblje(string jmbg)
        {
            try
            {
                if (string.IsNullOrEmpty(jmbg))
                {
                    return BadRequest("Morate popuniti polja");
                }

                DataProvider.ObrisiNemedicinskoOsoblje(jmbg);

                return Ok("Uspesno obrisano osoblje sa JMBG-om: " + jmbg);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}
