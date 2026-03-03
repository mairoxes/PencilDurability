namespace PencilDurability.Models;

public class Paper
{
    public string Text { get; private set; } = string.Empty;

    public Paper(string initialText = "")
    {
        Text = initialText;
    }

    public void Append(char c) => Text += c;
    public void Append(string text) => Text += text;

    public int EditAt(int position, string text, int durability)
    {
        var chars = Text.ToCharArray();
        for (int i = 0; i < text.Length && position + i < chars.Length; i++)
        {
            if (durability <= 0) break;

            if (chars[position + i] == ' ')
                chars[position + i] = text[i];
            else
                chars[position + i] = '@';

            durability--;
        }
        Text = new string(chars);
        return durability;
    }

    public int Erase(string word, int eraserDurability)
    {
        var index = Text.LastIndexOf(word);
        if (index < 0) return eraserDurability;

        var chars = Text.ToCharArray();
        for (int i = index + word.Length - 1; i >= index; i--)
        {
            if (!char.IsWhiteSpace(chars[i]))
            {
                if (eraserDurability <= 0) continue;
                eraserDurability--;
            }
            chars[i] = ' ';
        }
        Text = new string(chars);
        return eraserDurability;
    }
}
