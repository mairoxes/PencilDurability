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

    [HttpPost("configure")]
    public ActionResult Configure([FromBody] ConfigureRequest request)
    {
        _service.Configure(request.Durability, request.Length, request.EraserDurability);
        return Ok();
    }

    [HttpPost("write")]
    public ActionResult<PaperResponse> Write([FromBody] WriteRequest request)
    {
        _service.Write(request.Text);
        return Ok(new PaperResponse { Text = _service.PaperText });
    }

    [HttpPost("erase")]
    public ActionResult<PaperResponse> Erase([FromBody] EraseRequest request)
    {
        _service.Erase(request.Word);
        return Ok(new PaperResponse { Text = _service.PaperText });
    }

    [HttpPost("edit")]
    public ActionResult<PaperResponse> Edit([FromBody] EditRequest request)
    {
        _service.Edit(request.Position, request.Text);
        return Ok(new PaperResponse { Text = _service.PaperText });
    }

    [HttpGet("paper")]
    public ActionResult<PaperResponse> GetPaper()
    {
        return Ok(new PaperResponse { Text = _service.PaperText });
    }
}

public class ConfigureRequest
{
    public int Durability { get; set; }
    public int Length { get; set; }
    public int EraserDurability { get; set; }
}
public class WriteRequest { public string Text { get; set; } = ""; }
public class EraseRequest { public string Word { get; set; } = ""; }
public class EditRequest { public int Position { get; set; } public string Text { get; set; } = ""; }
public class PaperResponse { public string Text { get; set; } = ""; }
