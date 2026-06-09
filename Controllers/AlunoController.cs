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
    public class AlunoController : ControllerBase
    {
        private static List<Aluno> aluno = new List<Aluno>()
        {
            new Aluno
            {
                Matricula = 100,
               CPF = 05403030,
               Nome = "Evellyn",
            },
            new Aluno
            {
                Matricula = 200,
                CPF = 9033444,
                Nome = "Joana",
            },
            new Aluno
            {
                Matricula = 300,
                CPF = 58035803,
                Nome = "Ester"
            }
        };
       [HttpGet("Aluninhoss")] 
     public IActionResult Get()
        {
            return Ok(aluno);
        }
}
}