using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using aula_de_API.models;
using Microsoft.AspNetCore.Mvc;

namespace aula_de_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TimeController : ControllerBase
    {
        
        private static List<Time> meustimes = new List<Time>()
        {
           new Time
           {
               NomedoTime = "Grêmio"
           },
           new Time
           {
               NomedoTime = "Internacional"
           },
           new Time
           {
               NomedoTime = "Juventude"
           }
        };    
        [HttpGet]
         public ActionResult<List<Time>> Get()
        {
            
            return Ok(meustimes);
        }
    }
}