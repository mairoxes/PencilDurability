namespace PencilDurability.Models;

public class Pencil
{
    public void Write(Paper paper, string text)
    {
        paper.Text += text;
    }
}
