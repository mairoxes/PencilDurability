using FluentAssertions;
using PencilDurability.Models;

namespace PencilDurability.Tests;

public class PencilTests
{
    [Fact]
    public void Write_ShouldWriteTextOnPaper()
    {
        var pencil = new Pencil();
        var paper = new Paper();

        pencil.Write(paper, "hello");

        paper.Text.Should().Be("hello");
    }

    [Fact]
    public void Write_AppendsToExistingText()
    {
        var pencil = new Pencil();
        var paper = new Paper();

        pencil.Write(paper, "She sells sea shells");
        pencil.Write(paper, " down by the sea shore");

        paper.Text.Should().Be("She sells sea shells down by the sea shore");
    }

    [Fact]
    public void Write_LowercaseDegradesDurabilityByOne()
    {
        var pencil = new Pencil(4);
        var paper = new Paper();

        pencil.Write(paper, "aaaa");
        pencil.Write(paper, "a");

        paper.Text.Should().Be("aaaa ");
    }

    [Fact]
    public void Write_UppercaseDegradesDurabilityByTwo()
    {
        var pencil = new Pencil(4);
        var paper = new Paper();

        pencil.Write(paper, "Text");

        paper.Text.Should().Be("Tex ");
    }

    [Fact]
    public void Write_SpacesAndNewlinesCostNothing()
    {
        var pencil = new Pencil(4);
        var paper = new Paper();

        pencil.Write(paper, "a b c d");

        paper.Text.Should().Be("a b c d");
    }

    [Fact]
    public void Write_DullPencilWritesSpaces()
    {
        var pencil = new Pencil(0);
        var paper = new Paper();

        pencil.Write(paper, "hello");

        paper.Text.Should().Be("     ");
    }

    [Fact]
    public void Sharpen_RestoresDurability()
    {
        var pencil = new Pencil(4, 3);
        var paper = new Paper();

        pencil.Write(paper, "aaaa");
        pencil.Sharpen();
        pencil.Write(paper, "bb");

        paper.Text.Should().Be("aaaabb");
    }

    [Fact]
    public void Sharpen_ReducesLengthByOne()
    {
        var pencil = new Pencil(4, 2);
        var paper = new Paper();

        pencil.Sharpen();
        pencil.Sharpen();
        pencil.Write(paper, "aaaa");
        pencil.Sharpen();
        pencil.Write(paper, "a");

        paper.Text.Should().Be("aaaa ");
    }

    [Fact]
    public void Sharpen_DoesNothingWhenLengthIsZero()
    {
        var pencil = new Pencil(4, 0);
        var paper = new Paper();

        pencil.Write(paper, "aaaa");
        pencil.Sharpen();
        pencil.Write(paper, "a");

        paper.Text.Should().Be("aaaa ");
    }

    [Fact]
    public void Erase_RemovesLastOccurrence()
    {
        var pencil = new Pencil();
        var paper = new Paper();

        pencil.Write(paper, "How much wood would a woodchuck chuck if a woodchuck could chuck wood?");
        pencil.Erase(paper, "chuck");

        paper.Text.Should().Be("How much wood would a woodchuck chuck if a woodchuck could       wood?");
    }

    [Fact]
    public void Erase_TwiceRemovesSecondToLast()
    {
        var pencil = new Pencil();
        var paper = new Paper();

        pencil.Write(paper, "How much wood would a woodchuck chuck if a woodchuck could chuck wood?");
        pencil.Erase(paper, "chuck");
        pencil.Erase(paper, "chuck");

        paper.Text.Should().Be("How much wood would a woodchuck chuck if a wood      could       wood?");
    }

    [Fact]
    public void Erase_PreservesStringLength()
    {
        var pencil = new Pencil();
        var paper = new Paper();

        pencil.Write(paper, "abc def");
        pencil.Erase(paper, "def");

        paper.Text.Should().Be("abc    ");
        paper.Text.Length.Should().Be(7);
    }

    [Fact]
    public void Erase_EraserDegradesByOnePerChar()
    {
        var pencil = new Pencil(eraserDurability: 3);
        var paper = new Paper();

        pencil.Write(paper, "Buffalo Bill");
        pencil.Erase(paper, "Bill");

        paper.Text.Should().Be("Buffalo B   ");
    }

    [Fact]
    public void Erase_WhitespaceDoesntCostEraser()
    {
        var pencil = new Pencil(eraserDurability: 5);
        var paper = new Paper();

        pencil.Write(paper, "a b c d");
        pencil.Erase(paper, "a b c");

        paper.Text.Should().Be("      d");
    }

    [Fact]
    public void Erase_WornEraserStopsMidWord()
    {
        var pencil = new Pencil(eraserDurability: 2);
        var paper = new Paper();

        pencil.Write(paper, "hello");
        pencil.Erase(paper, "hello");

        paper.Text.Should().Be("hel  ");
    }

    [Fact]
    public void Edit_FillsInErasedGap()
    {
        var pencil = new Pencil();
        var paper = new Paper();
        paper.Text = "An       a day keeps the doctor away";

        pencil.Edit(paper, 3, "onion");

        paper.Text.Should().Be("An onion a day keeps the doctor away");
    }

    [Fact]
    public void Edit_CollisionProducesAtSymbol()
    {
        var pencil = new Pencil();
        var paper = new Paper();
        paper.Text = "An       a day keeps the doctor away";

        pencil.Edit(paper, 3, "artichoke");

        paper.Text.Should().Be("An artich@k@ay keeps the doctor away");
    }

    [Fact]
    public void Edit_DegradesPencilDurability()
    {
        var pencil = new Pencil(3);
        var paper = new Paper();
        paper.Text = "An       a day";

        pencil.Edit(paper, 3, "onion");

        paper.Text.Should().Be("An oni   a day");
    }
}
