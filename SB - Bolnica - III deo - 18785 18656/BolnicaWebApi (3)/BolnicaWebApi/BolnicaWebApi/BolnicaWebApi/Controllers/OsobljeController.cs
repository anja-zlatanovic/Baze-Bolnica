using DataBaseAccess;
using Microsoft.AspNetCore.Mvc;

namespace BolnicaWebApi.Controllers
{

    [ApiController]
    [Route("[controller]")]
    public class OsobljeController : ControllerBase
    {
        [HttpGet]
        [Route("VratiSvaOsoblja")]

        public IActionResult VratiSvaOsoblja()
        {
            try
            {
                return Ok(DataProvider.vratiSvaOsoblja());
            }
            catch(Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet]
        [Route("VratiOsoblje/{JMBG}")]

        public IActionResult VratiOsoblje(string JMBG)
        {
            try
            {
                if(string.IsNullOrEmpty(JMBG))
                {
                    return BadRequest("Morate popuniti sva polja");
                }
                return Ok(DataProvider.VratiOsoblje(JMBG));
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }


        [HttpDelete]
        [Route("ObrisiOsoblje/{jmbg}")]

        public IActionResult ObrisiOsoblje(string jmbg)
        {
            try
            {
                if(string.IsNullOrEmpty(jmbg))
                {
                    return BadRequest("Morate popuniti polja");
                }

                DataProvider.ObrisiOsoblje(jmbg);

                return Ok("Uspesno obrisano osoblje sa JMBG-om: " + jmbg);
            }
            catch(Exception e)
            {
                return BadRequest(e.Message);
            }
        }




    }


}
