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
            if (_durability > 0)
            {
                paper.Text += c;
                _durability--;
            }
            else
            {
                paper.Text += ' ';
            }
        }
    }
}
