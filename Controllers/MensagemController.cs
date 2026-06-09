using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using aula_de_API.models;

namespace aula_de_API.Controllers
{
        [ApiController]
        [Route("api/[controller]")]
    public class MensagemController : ControllerBase
    {
        [HttpGet]
 public ActionResult<Mensagem> Get()
        {
            var minhamensagem = new Mensagem
            {
                Mensagemm = "Bem-vindo à API .NET 8."
            };
            return Ok(minhamensagem);
        }
    }
}