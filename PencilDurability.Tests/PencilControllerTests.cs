using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using PencilDurability.Controllers;
using PencilDurability.Services;

namespace PencilDurability.Tests;

public class PencilControllerTests
{
    [Fact]
    public void Write_ReturnsPaperText()
    {
        var mock = new Mock<IPencilService>();
        mock.Setup(s => s.PaperText).Returns("wood chuck");
        var controller = new PencilController(mock.Object);

        var result = controller.Write(new WriteRequest { Text = "wood chuck" });

        var ok = result.Result as OkObjectResult;
        var response = ok!.Value as PaperResponse;
        response!.Text.Should().Be("wood chuck");
        mock.Verify(s => s.Write("wood chuck"), Times.Once);
    }

    [Fact]
    public void FullScenario_ConfigureWriteEraseEdit()
    {
        var mock = new Mock<IPencilService>();
        mock.Setup(s => s.PaperText).Returns("How much      would a woodchuck chuck");
        var controller = new PencilController(mock.Object);

        controller.Configure(new ConfigureRequest { Durability = 40, Length = 4, EraserDurability = 20 });
        controller.Write(new WriteRequest { Text = "How much wood would a woodchuck chuck" });
        controller.Erase(new EraseRequest { Word = "wood" });
        controller.Edit(new EditRequest { Position = 9, Text = "could" });

        var paper = controller.GetPaper();
        var ok = paper.Result as OkObjectResult;
        var response = ok!.Value as PaperResponse;
        response!.Text.Should().Be("How much      would a woodchuck chuck");

        mock.Verify(s => s.Configure(40, 4, 20), Times.Once);
        mock.Verify(s => s.Write("How much wood would a woodchuck chuck"), Times.Once);
        mock.Verify(s => s.Erase("wood"), Times.Once);
        mock.Verify(s => s.Edit(9, "could"), Times.Once);
    }
}
