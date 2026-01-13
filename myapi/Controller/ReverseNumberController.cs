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
    public class ReverseNumber : ControllerBase
    {
       private readonly ReverseNumberService _service;

    public ReverseNumber(ReverseNumberService service)
    {
        _service = service;
    }

    [HttpGet("Reverse")]
    public IActionResult Reverse(string numbers)
    {
        if (string.IsNullOrWhiteSpace(numbers))
            return BadRequest("You need to enter a number.");

        var result = _service.Reverse(numbers);

        if (result.StartsWith("Error"))
            return BadRequest(result);

        return Ok(result);
    }



    }
}