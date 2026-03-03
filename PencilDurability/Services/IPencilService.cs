namespace PencilDurability.Services;

public interface IPencilService
{
    string PaperText { get; }
    int Durability { get; }
    int Length { get; }
    int EraserDurability { get; }
    void Configure(int durability, int length, int eraserDurability);
    void Write(string text);
    void Sharpen();
    void Erase(string word);
    void Edit(int position, string text);
}
