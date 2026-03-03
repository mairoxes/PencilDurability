namespace PencilDurability.Controllers;

public class ConfigureRequest
{
    public int Durability { get; set; }
    public int Length { get; set; }
    public int EraserDurability { get; set; }
}

public class WriteRequest { public string Text { get; set; } = ""; }
public class EraseRequest { public string Word { get; set; } = ""; }
public class EditRequest
{
    public int Position { get; set; }
    public string Text { get; set; } = "";
}
public class PaperResponse { public string Text { get; set; } = ""; }
public class StatusResponse
{
    public string Text { get; set; } = "";
    public int Durability { get; set; }
    public int Length { get; set; }
    public int EraserDurability { get; set; }
}
