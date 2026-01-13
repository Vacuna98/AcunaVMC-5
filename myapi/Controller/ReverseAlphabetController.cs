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
    public class ReverseAlphabet : ControllerBase
    {
        private readonly ReverseAlphabetService _service;

    public ReverseAlphabet(ReverseAlphabetService service)
    {
        _service = service;
    }

    [HttpGet("Reverse")]
    public IActionResult Reverse(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return BadRequest("Enter a Value.");

        var result = _service.Reverse(value);

        if (result.StartsWith("Error"))
            return BadRequest(result);

        return Ok(result);
    }
    }
}