using DotnetStarter;
using Xunit;

namespace DotnetStarter.Tests;

public class CalculatorTests
{
    [Fact]
    public void Add_LaeggerToTalSammen()
    {
        Assert.Equal(5, Calculator.Add(2, 3));
    }

    [Fact]
    public void Subtract_TraekkerBFraA()
    {
        Assert.Equal(2, Calculator.Subtract(5, 3));
    }
}
