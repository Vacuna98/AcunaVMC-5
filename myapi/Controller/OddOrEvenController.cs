using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Services;

namespace Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class OddOrEvenController : ControllerBase
    {
        private readonly OddOrEvenService _service;

    public OddOrEvenController(OddOrEvenService service)
    {
        _service = service;
    }

    [HttpGet("Check")]
    public IActionResult Check(int number)
    {
        return Ok(_service.Check(number));
    }
    }
}
