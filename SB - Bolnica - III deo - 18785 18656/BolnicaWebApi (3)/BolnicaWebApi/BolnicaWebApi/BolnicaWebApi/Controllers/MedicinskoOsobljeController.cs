using DataBaseAccess;
using Microsoft.AspNetCore.Mvc;

namespace BolnicaWebApi.Controllers
{

    [ApiController]
    [Route("[controller]")]
    public class MedicinskoOsobljeController : ControllerBase
    {
        [HttpGet]
        [Route("VratiSvaMedicinskaOsoblja")]

        public IActionResult VratiSvaOsoblja()
        {
            try
            {
                return Ok(DataProvider.vratiSvaMedicinskaOsoblja());
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet]
        [Route("VratiMedicinskoOsoblje/{JMBG}")]

        public IActionResult VratiOsoblje(string JMBG)
        {
            try
            {
                if (string.IsNullOrEmpty(JMBG))
                {
                    return BadRequest("Morate popuniti sva polja");
                }
                return Ok(DataProvider.VratiMedicinskoOsoblje(JMBG));
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }


        [HttpDelete]
        [Route("ObrisiMedicinskoOsoblje/{jmbg}")]

        public IActionResult ObrisiOsoblje(string jmbg)
        {
            try
            {
                if (string.IsNullOrEmpty(jmbg))
                {
                    return BadRequest("Morate popuniti polja");
                }

                DataProvider.ObrisiMedicinskoOsoblje(jmbg);

                return Ok("Uspesno obrisano osoblje sa JMBG-om: " + jmbg);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}
