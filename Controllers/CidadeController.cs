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
    public class CidadeController : ControllerBase // cidadecontroller e o garcom esperando o CLiente pedir
    {
      [HttpGet] // cliente gritando. quando o garcom ouve ele pega a forma de biscoito, CRIA UM DE VDD e cola a etiqueta caxias do sul
      public ActionResult<Cidade> Get()
        {
            var minhaCidade = new Cidade //O var cria uma caixinha vazia que aceita qualquer cidade.
            {
                Cidades = "Caxias do Sul"
                
                
            };
            return Ok (minhaCidade);
        }
    }  
}