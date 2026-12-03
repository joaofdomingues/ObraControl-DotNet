using ObraControl.VbRules;
using Xunit;

namespace ObraControl.Tests;

public class VbBudgetAlertTests
{
    [Theory]
    [InlineData(10000, 5000, 1000, "OK")]
    [InlineData(10000, 8000, 1000, "WARNING_HIGH_USAGE")]
    [InlineData(10000, 9000, 1500, "EXCEEDED")]
    [InlineData(0, 100, 50, "INVALID_BUDGET")]
    public void EvaluateBudgetStatus_ReturnsExpectedStatus(decimal total, decimal spent, decimal pending, string expected)
    {
        var result = BudgetAlertEvaluator.EvaluateBudgetStatus(total, spent, pending);
        Assert.Equal(expected, result);
    }
}
