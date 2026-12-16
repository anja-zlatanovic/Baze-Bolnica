using DataBaseAccess;
using DataBaseAccess.DTOs;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace BolnicaWebApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class OdeljenjeController : ControllerBase
    {
        [HttpGet]
        [Route("VratiSvaOdeljenja")]

        public IActionResult VratiSvaOdeljenja()
        {
            try
            {
                return Ok(DataProvider.vratiOdeljenja());
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpGet]
        [Route("VratiPacijenteStacionareIzOdeljenja/{sifra}")]

        public IActionResult VratiSvaOdeljenja(string sifra)
        {
            try
            {
                return Ok(DataProvider.vratiPacijenteStacionareIzOdeljenja(sifra));
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }


        [HttpGet]
        [Route("VratiOdeljenje/{sifra}")]

        public IActionResult VratiOdeljenje(string sifra)
        {
            try
            {
                return Ok(DataProvider.vratiOdeljenje(sifra));
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPost]
        [Route("DodajOdeljenje")]

        public IActionResult DodajOdeljenje([FromBody] OdeljenjeView odeljenje)
        {
            try
            {
                if (string.IsNullOrEmpty(odeljenje.Sifra) ||
                    string.IsNullOrEmpty(odeljenje.Tip) ||
                    string.IsNullOrEmpty(odeljenje.JmbgHigijenicar) ||
                    string.IsNullOrEmpty(odeljenje.JmbgSpecijalista) ||
                    string.IsNullOrEmpty(odeljenje.NazivBolnice))
                {
                    return BadRequest("Morate popuniti odgovarajuce podatke");
                }

                if (odeljenje.Sifra.Length != 3)
                {
                    return BadRequest("Sifra odeljenja mora biti duzine 3");
                }


                DataProvider.dodajOdeljenje(odeljenje);
                return Ok($"Uspesno ste dodali odeljenje: {odeljenje.Tip} sa sifrom: {odeljenje.Sifra}");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpDelete]
        [Route("ObrisiOdeljenja/{sifra}")]

        public IActionResult ObrisiOdeljenje(string sifra)
        {
            try
            {
                DataProvider.obrisiOdeljenje(sifra);
                return Ok($"Uspesno ste obrisali odeljenje sa sifrom: {sifra}");
            }
            catch (Exception e)
            {
                return BadRequest(e.Message);
            }
        }

        [HttpPut]
        [Route("IzmeniOdeljenje/{sifra}/{tip}/{jmbgSpecijaliste}/{jmbgHigijenicara}")]

        public IActionResult IzmeniOdeljenje(string sifra, string tip, string jmbgSpecijaliste, string jmbgHigijenicara)
        {
            try
            {
                if( string.IsNullOrEmpty(sifra) ||
                    string.IsNullOrEmpty(tip) ||
                    string.IsNullOrEmpty(jmbgSpecijaliste) ||
                    string.IsNullOrEmpty(jmbgHigijenicara))
                {
                    return BadRequest("Morate uneti sve podatke");
                }

                DataProvider.IzmeniOdeljenje(sifra,tip,jmbgSpecijaliste,jmbgHigijenicara);

                return Ok("Uspesno ste izmenili odeljenje: " + sifra);


            }
            catch(Exception e)
            {
                return BadRequest(e.ToString());
            }
        }



    }

    
}
