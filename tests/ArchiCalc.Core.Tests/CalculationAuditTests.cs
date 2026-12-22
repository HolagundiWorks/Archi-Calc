using ArchiCalc.Core;
using Xunit;

namespace ArchiCalc.Core.Tests;

/// <summary>Boundary and formula checks for the calculators, each worked out by hand.</summary>
public sealed class CalculationAuditTests
{
    // ------------------------------------------------------------ Arithmetic

    [Theory]
    [InlineData("0.1+0.2", "0.3")]
    [InlineData("2^3^2", "512")]
    [InlineData("-2^2", "-4")]
    [InlineData("10%", "0.1")]
    [InlineData("200*10%", "20")]
    [InlineData("ROUND(2.5,0)", "3")]
    [InlineData("ROUND(-2.5,0)", "-3")]
    [InlineData("ROUND(1.005,2)", "1.01")]
    [InlineData("(1+2)*(3+4)", "21")]
    [InlineData("7 − 2 × 3 ÷ 2", "4")]
    [InlineData("0^0", "1")]
    [InlineData("2^-2", "0.25")]
    [InlineData(".5+.5", "1")]
    public void ArithmeticMatchesHandCalculation(string expression, string expected) =>
        Assert.Equal(decimal.Parse(expected, System.Globalization.CultureInfo.InvariantCulture), Arithmetic.Evaluate(expression));

    [Theory]
    [InlineData("1/0", typeof(DivideByZeroException))]
    [InlineData("0^-1", typeof(DivideByZeroException))]
    [InlineData("79228162514264337593543950335+1", typeof(OverflowException))]
    [InlineData("79228162514264337593543950335*2", typeof(OverflowException))]
    [InlineData("", typeof(FormatException))]
    [InlineData("1e3", typeof(FormatException))]
    [InlineData("1..2", typeof(FormatException))]
    [InlineData("(2)(3)", typeof(FormatException))]
    [InlineData("2^0.5", typeof(FormatException))]
    [InlineData("ROUND(1,11)", typeof(FormatException))]
    [InlineData("1+", typeof(FormatException))]
    public void ArithmeticRejectsInvalidInputWithoutCrashing(string expression, Type error) =>
        Assert.Throws(error, () => Arithmetic.Evaluate(expression));

    [Fact]
    public void DeepNestingIsRejected() =>
        Assert.Throws<FormatException>(() => Arithmetic.Evaluate(new string('(', 70) + "1" + new string(')', 70)));

    // ---------------------------------------------------- Architect calculator

    [Theory]
    [InlineData("10'6\"", "3.2004")]
    [InlineData("10' 6\"", "3.2004")]
    [InlineData("6\"", "0.1524")]
    [InlineData("2.5'", "0.762")]
    [InlineData("3 + 1'", "3.3048")]
    public void ImperialInputConvertsToMetres(string expression, string metres) =>
        Assert.Equal(decimal.Parse(metres, System.Globalization.CultureInfo.InvariantCulture),
            ArchitectCalculator.Measure(expression).Metres);

    [Theory]
    [InlineData("10'6", "3.2004")]
    [InlineData("10' 6", "3.2004")]
    public void FeetWithoutAClosingInchMarkReadAsFeetAndInches(string expression, string metres) =>
        Assert.Equal(decimal.Parse(metres, System.Globalization.CultureInfo.InvariantCulture),
            ArchitectCalculator.Measure(expression).Metres);

    [Theory]
    [InlineData("10′−2″", "2.9972")]
    [InlineData("10' − 2\"", "2.9972")]
    [InlineData("5′−2′", "0.9144")]
    [InlineData("5' − 2'", "0.9144")]
    [InlineData("5' - 2'", "0.9144")]
    [InlineData("10'6\" − 2'", "2.5908")]
    [InlineData("10'-6\"", "2.8956")]
    public void MinusBetweenFeetValuesSubtracts(string expression, string metres) =>
        Assert.Equal(decimal.Parse(metres, System.Globalization.CultureInfo.InvariantCulture),
            ArchitectCalculator.Measure(expression).Metres);

    [Theory]
    [InlineData("10'-6\"", "10′ − 6″")]
    [InlineData("10′−2″", "10′ − 2″")]
    [InlineData("5' - 2'", "5′ − 2′")]
    [InlineData("12-2", "12 − 2")]
    public void PrettyShowsEveryBinaryMinusAsSubtraction(string expression, string shown) =>
        Assert.Equal(shown, ArchitectCalculator.Pretty(expression));

    [Fact]
    public void UppercaseAndSpacedSeparatorsAgree()
    {
        Assert.Equal(200m, ArchitectCalculator.Measure("10 X 20").SquareMetres);
        Assert.Equal(200m, ArchitectCalculator.Measure("10 * 20 ").SquareMetres);
        Assert.Equal(200m, ArchitectCalculator.Measure("10 × 20").SquareMetres);
    }

    [Fact]
    public void ZeroDimensionGivesZeroArea() => Assert.Equal(0m, ArchitectCalculator.Measure("10x0").SquareMetres);

    [Theory]
    [InlineData(0.0, "0.00")]
    [InlineData(1234.565, "1,234.57")]
    [InlineData(-0.004, "0.00")]
    public void NumbersShowTwoDecimalsWithoutNegativeZero(double value, string expected) =>
        Assert.Equal(expected, ArchitectCalculator.Number((decimal)value));

    [Theory]
    [InlineData("11.999", "12'-0\"")]
    [InlineData("0.5", "0'-6\"")]
    [InlineData("0.0052", "0'-1/16\"")]
    public void FeetAndInchesRoundToSixteenths(string feet, string expected) =>
        Assert.Equal(expected, ArchitectCalculator.FeetAndInches(decimal.Parse(feet, System.Globalization.CultureInfo.InvariantCulture)));
}
