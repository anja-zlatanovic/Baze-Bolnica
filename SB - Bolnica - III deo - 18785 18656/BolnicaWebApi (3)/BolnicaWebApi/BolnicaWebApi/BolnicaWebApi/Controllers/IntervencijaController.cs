using DataBaseAccess;
using DataBaseAccess.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace BolnicaWebApi.Controllers
{


    [ApiController]
    [Route("[controller]")]
    public class IntervencijaController : ControllerBase
    {
        [HttpGet]
        [Route("VratiSveIntervencije")]

        public IActionResult VratiSveIntervencije()
        {
            try
            {
                return Ok(DataProvider.vratiSveIntervencije());
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet]
        [Route("VratiSveIntervencijeStomatologa/{jmbg}")]

        public IActionResult VratiSveIntervencijeStomatologa(string jmbg)
        {
            try
            {
                return Ok(DataProvider.vratiIntervencijeStomatologa(jmbg));
            }
            catch(Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet]
        [Route("VratiIntervenciju/{id}")]

        public IActionResult VratiIntervenciju(int id)
        {
            try
            {
                return Ok(DataProvider.vratiIntervenciju(id));
            }
            catch( Exception e )
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPut]
        [Route("IzmeniIntervenciju/{id}/{vrstaIntervencije}")]

        public IActionResult IzmeniIntervenciju(int id,string vrstaIntervencije)
        {
            try
            {
                IntervencijaView intervencija = DataProvider.vratiIntervenciju(id);
                intervencija.VrstaIntervencije = vrstaIntervencije;
                DataProvider.izmeniIntervenciju(intervencija);
                return Ok(intervencija);
            }
            catch(Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpDelete]
        [Route("ObrisiIntervenciju/{id}")]

        public IActionResult ObrisiIntervenciju(int id)
        {
            try
            {
                DataProvider.obrisiIntervenciju(id);
                return Ok("Uspesno ste obrisali intervenciju sa ID-em:" + id);
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("DodajIntervenciju")]

        public IActionResult DodajIntervenciju([FromBody] IntervencijaView i)
        {
            try
            {
                DataProvider.dodajIntervenciju(i);
                return Ok("Uspesno ste dodali intervenciju sa ID-em:" + i.ID);
            }
            catch(Exception e)
            {
                return BadRequest(e.Message);
            }
        }

    }
}
 