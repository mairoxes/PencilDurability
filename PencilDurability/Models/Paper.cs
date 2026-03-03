namespace PencilDurability.Models;

public class Paper
{
    public string Text { get; set; } = string.Empty;

    public void EditAt(int position, string text)
    {
        var chars = Text.ToCharArray();
        for (int i = 0; i < text.Length && position + i < chars.Length; i++)
        {
            if (chars[position + i] == ' ')
                chars[position + i] = text[i];
            else
                chars[position + i] = '@';
        }
        Text = new string(chars);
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
