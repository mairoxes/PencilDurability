namespace PencilDurability.Models;

public class Pencil
{
    private int _durability;

    public Pencil(int durability = int.MaxValue)
    {
        _durability = durability;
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
