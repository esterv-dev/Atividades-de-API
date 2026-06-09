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
    public class CarroController : ControllerBase
    {
        private static List<Carro> carro= new List<Carro>()
        {
            new Carro
            {
                Marca = "Chevrolet",
                Nome = "Corsa",
                Ano = 2009,
            
            },
            new Carro
            {
                Marca = "Toyota",
                Nome = "Corolla",
                Ano = 2015,
            },
            new Carro
            {
                Marca = "Fiat",
                Nome = "Uno",
                Ano = 2003
            }
        } ;

        [HttpGet ("Carrinhos")]
        public IActionResult Get()
        {
           return Ok(carro);
        }
       
       
    }
}