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
}
