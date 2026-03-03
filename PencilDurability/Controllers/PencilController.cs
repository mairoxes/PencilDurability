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

    [HttpPost("reset")]
    public ActionResult<StatusResponse> Reset([FromBody] ConfigureRequest request)
    {
        _service.Configure(request.Durability, request.Length, request.EraserDurability);
        return Ok(GetStatus());
    }

    [HttpPost("write")]
    public ActionResult<PaperResponse> Write([FromBody] WriteRequest request)
    {
        _service.Write(request.Text);
        return Ok(new PaperResponse { Text = _service.PaperText });
    }

    [HttpPost("sharpen")]
    public ActionResult<StatusResponse> Sharpen()
    {
        _service.Sharpen();
        return Ok(GetStatus());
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

    [HttpGet("status")]
    public ActionResult<StatusResponse> Status()
    {
        return Ok(GetStatus());
    }

    private StatusResponse GetStatus() => new StatusResponse
    {
        Text = _service.PaperText,
        Durability = _service.Durability,
        Length = _service.Length,
        EraserDurability = _service.EraserDurability
    };
}
