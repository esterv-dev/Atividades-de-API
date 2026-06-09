using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using aula_de_API.models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace aula_de_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LivrosController : ControllerBase
    {
        [HttpGet]
        public ActionResult<Livros> Get()
        {
            var meuslivros = new Livros {
                NomedosLivros = "Clean Code, Dom Casmurro, O Hobbit"
            };
           
            return Ok(meuslivros);
        }
    }
}