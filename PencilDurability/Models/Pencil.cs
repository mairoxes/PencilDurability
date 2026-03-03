namespace PencilDurability.Models;

public class Pencil
{
    private int _durability;
    private readonly int _initialDurability;
    private int _length;

    public Pencil(int durability = int.MaxValue, int length = 0)
    {
        _durability = durability;
        _initialDurability = durability;
        _length = length;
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
        paper.Erase(word);
    }

    public void Write(Paper paper, string text)
    {
        foreach (var c in text)
        {
            if (char.IsWhiteSpace(c))
            {
                paper.Text += c;
                continue;
            }

            var cost = char.IsUpper(c) ? 2 : 1;
            if (_durability >= cost)
            {
                paper.Text += c;
                _durability -= cost;
            }
            else
            {
                paper.Text += ' ';
            }
        }
    }
}
