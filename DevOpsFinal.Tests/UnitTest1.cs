using Xunit;

namespace DevOpsFinal.Tests;

public class GreetingTests
{
    [Fact]
    public void GetMessage_ReturnsHolaMundo()
    {
        string message = Greeting.GetMessage();

        Assert.Equal("Hola mundo", message);
    }
}