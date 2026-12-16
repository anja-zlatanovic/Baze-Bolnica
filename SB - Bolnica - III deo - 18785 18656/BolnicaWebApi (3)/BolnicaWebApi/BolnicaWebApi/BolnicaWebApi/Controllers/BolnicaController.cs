using Microsoft.AspNetCore.Mvc;
using DataBaseAccess;
namespace BolnicaWebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]

    public class BolnicaController : ControllerBase
    {
        [HttpGet]
        [Route("VratiSvePodatkeOBolnici")]

        public IActionResult VratiBolnicu()
        {
            try
            {
                return Ok(DataProvider.VratiBolnicu());
            }
            catch(Exception e)
            {
                return BadRequest(e.Message);
            }
        }
    }
}
