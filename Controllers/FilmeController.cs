using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using aula_de_API.models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;
namespace aula_de_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FilmeController : ControllerBase
    {
        [HttpGet]
        public ActionResult<Filme> Get()
        {
            var meusfilmes = new Filme
            {
                NomesdosFilmes = "Vingadores, Matrix, Interestelar"
            };
            return Ok(meusfilmes);
        }
    }
}