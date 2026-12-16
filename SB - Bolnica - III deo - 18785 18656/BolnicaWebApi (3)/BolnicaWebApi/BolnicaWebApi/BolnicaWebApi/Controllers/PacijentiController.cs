using DataBaseAccess;
using Microsoft.AspNetCore.Mvc;

namespace BolnicaWebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PacijentiController : ControllerBase
    {
        [HttpGet]
        [Route("VratiSvePacijente")]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult GetPacijenti()
        {
            try
            {
                return new JsonResult(DataProvider.vratiPacijente());
            }
            catch (Exception e)
            {
                return BadRequest(e.ToString());
            }
        }



        [HttpGet]
        [Route("VratiPacijenta/{JMBG}")]

        public IActionResult VratiPacijenta([FromRoute] string JMBG)
        {
            try
            {
                return Ok(DataProvider.vratiPacijenta(JMBG));
            }
            catch(Exception e)
            {
                return BadRequest(e.ToString());
            }
        }
    }
}


