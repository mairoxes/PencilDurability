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
}
