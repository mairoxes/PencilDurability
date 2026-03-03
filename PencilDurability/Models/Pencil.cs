namespace PencilDurability.Models;

public class Pencil
{
    private int _durability;
    private readonly int _initialDurability;
    private int _length;
    private int _eraserDurability;

    public int Durability => _durability;
    public int Length => _length;
    public int EraserDurability => _eraserDurability;

    public Pencil(int durability = int.MaxValue, int length = 0, int eraserDurability = int.MaxValue)
    {
        _durability = durability;
        _initialDurability = durability;
        _length = length;
        _eraserDurability = eraserDurability;
    }

    public void Sharpen()
    {
        if (_length > 0)
        {
            _durability = _initialDurability;
            _length--;
        }
    }

    public void Erase(Paper paper, string word)
    {
        _eraserDurability = paper.Erase(word, _eraserDurability);
    }

    public void Edit(Paper paper, int position, string text)
    {
        _durability = paper.EditAt(position, text, _durability);
    }

    public void Write(Paper paper, string text)
    {
        foreach (var c in text)
        {
            if (char.IsWhiteSpace(c))
            {
                paper.Append(c);
                continue;
            }

            var cost = char.IsUpper(c) ? 2 : 1;
            if (_durability >= cost)
            {
                paper.Append(c);
                _durability -= cost;
            }
            else
            {
                paper.Append(' ');
            }
        }
    }
}
