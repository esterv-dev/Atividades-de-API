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
    public class StatusController : ControllerBase
    {
        [HttpGet]
        public ActionResult<Status> Get()
        {
            var meusstatus = new Status
            {
                 SituacaoStatus = "API Online"
            };
            return Ok(meusstatus);
        }
    }
}