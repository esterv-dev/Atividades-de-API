using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using aula_de_API.models;
using Microsoft.AspNetCore.Mvc;

namespace aula_de_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class Usuario2Controller : ControllerBase
    {
        [HttpGet]
        public ActionResult<Usuario2> Get()
        {
            var meusdados = new Usuario2
            {
                Nome = "Thiago",
                Idade = 30
            };
            return Ok(meusdados);
        }
    }
}