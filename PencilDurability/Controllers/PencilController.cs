using Microsoft.AspNetCore.Mvc;
using PencilDurability.Services;

namespace PencilDurability.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PencilController : ControllerBase
{
    private readonly IPencilService _service;

    public PencilController(IPencilService service)
    {
        _service = service;
    }

    [HttpPost("write")]
    public ActionResult<PaperResponse> Write([FromBody] WriteRequest request)
    {
        _service.Write(request.Text);
        return Ok(new PaperResponse { Text = _service.PaperText });
    }
}

public class WriteRequest { public string Text { get; set; } = ""; }
public class PaperResponse { public string Text { get; set; } = ""; }
