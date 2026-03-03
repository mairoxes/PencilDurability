using PencilDurability.Models;

namespace PencilDurability.Services;

public class PencilService : IPencilService
{
    private Pencil _pencil = new();
    private Paper _paper = new();

    public string PaperText => _paper.Text;
    public int Durability => _pencil.Durability;
    public int Length => _pencil.Length;
    public int EraserDurability => _pencil.EraserDurability;

    public void Configure(int durability, int length, int eraserDurability)
    {
        _pencil = new Pencil(durability, length, eraserDurability);
        _paper = new Paper();
    }

    public void Write(string text) => _pencil.Write(_paper, text);

    public void Sharpen() => _pencil.Sharpen();

    public void Erase(string word) => _pencil.Erase(_paper, word);

    public void Edit(int position, string text) => _pencil.Edit(_paper, position, text);
}
