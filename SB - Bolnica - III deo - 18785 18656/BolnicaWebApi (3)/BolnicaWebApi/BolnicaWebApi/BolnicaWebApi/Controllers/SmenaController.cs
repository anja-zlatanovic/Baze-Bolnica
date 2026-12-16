using DataBaseAccess;
using Microsoft.AspNetCore.Mvc;

namespace BolnicaWebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class SmenaController : ControllerBase
    {
        [HttpGet]
        [Route("VratiSveSmene")]

        public IActionResult VratiSveSmene()
        {
            try
            {
                return Ok(DataProvider.vratiSmene());
            }
            catch(Exception e)
            {
                return BadRequest(e.Message);
            }
        }


        [HttpGet]
        [Route("VratiSmenu/{id}")]

        public IActionResult VratiSmenu(int id)
        {
            try
            {
                return Ok(DataProvider.VratiSmenu(id));
            }
            catch(Exception e)
            {
                return BadRequest(e.Message);
            }
        }

    }
}
