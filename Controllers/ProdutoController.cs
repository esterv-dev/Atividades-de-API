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
    public class ProdutoController : ControllerBase
    {
            private static List<Produto> produtos = new List<Produto>()
            {
                  new Produto {
            Id = 1,
            Nome = "Notebook",
            Preco = 1500,
            },
            new Produto
            {
                Id = 2,
                Nome = "Televisão",
                Preco = 3000,
            },
            new Produto
            {
                Id= 3,
                Nome = "Geladeira",
                Preco = 4500,
            },
            new Produto
            {
                Id= 4 ,
                Nome = "Cama",
                Preco = 1200
            }
           
        
        };
        [HttpGet("Produtinhoss")]
        public IActionResult Get()
        {
            return Ok(produtos);
        }
      


    }

}