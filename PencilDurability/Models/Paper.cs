namespace PencilDurability.Models;

public class Paper
{
    public string Text { get; set; } = string.Empty;

    public void Erase(string word)
    {
        var index = Text.LastIndexOf(word);
        if (index < 0) return;

        var chars = Text.ToCharArray();
        for (int i = index; i < index + word.Length; i++)
            chars[i] = ' ';
        Text = new string(chars);
    }
}
