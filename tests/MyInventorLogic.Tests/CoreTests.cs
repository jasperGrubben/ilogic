using MyInventorLogic.Core;
using MyInventorLogic.Flenzen;
using Xunit;

namespace MyInventorLogic.Tests
{
    public class NumberHelperTests
    {
        [Fact]
        public void FileKey_JoinsAllDimensions()
        {
            var model = new Input
            {
                InputLength = 500, InputWidth = 300,
                InputFlangeHeight = 120, InputFlangeWidth = 80, InputHoleDiameter = 12
            };
            Assert.Equal("500x300_120_80_12", NumberHelper.FileKey(model));
        }

        [Fact]
        public void BlockFileKey_UsesLengthWidthAndHeight()
        {
            var model = new Input
            {
                InputLength = 500, InputWidth = 300, InputHeight = 120
            };
            Assert.Equal("500x300x120", NumberHelper.BlockFileKey(model));
        }

        [Theory]
        [InlineData(0, 0, 0, 0, 0, false)]
        [InlineData(500, 300, 120, 80, 12, true)]
        public void IsValid_RequiresAllDimensions(
            double length, double width, double flangeHeight, double flangeWidth, double holeDiameter, bool expected)
        {
            var model = new Input
            {
                InputLength = length, InputWidth = width, InputFlangeHeight = flangeHeight,
                InputFlangeWidth = flangeWidth, InputHoleDiameter = holeDiameter
            };
            Assert.Equal(expected, model.IsValid);
        }

        [Theory]
        [InlineData(500, 300, 120, true)]
        [InlineData(500, 300, 0, false)]
        public void IsBlockValid_RequiresOnlyPositiveBlockDimensions(
            double length, double width, double height, bool expected)
        {
            var model = new Input
            {
                InputLength = length, InputWidth = width, InputHeight = height
            };
            Assert.Equal(expected, model.IsBlockValid);
        }
    }

    public class RuleHostTests
    {
        [Fact]
        public void Run_DispatchesRegisteredType_CaseInsensitive()
        {
            var called = false;
            var host = new RuleHost();
            host.Register("Flenzen", _ => called = true);
            host.Run("flenzen", new Input());
            Assert.True(called);
        }
    }

    public class CompairTests
    {
        [Theory]
        [InlineData("HoekInY:1", "HoekInY", true)]
        [InlineData("HoekInY", "HoekInY", true)]
        [InlineData("HoekInX", "HoekInY", false)]
        public void NameMatches_MatchesExactOrIndexed(string occurrence, string part, bool expected)
            => Assert.Equal(expected, Compair.NameMatches(occurrence, part));

        [Theory]
        [InlineData("HoekInX", new[] { "HoekInX", "HoekInY" })]
        [InlineData("HoekInY", new[] { "HoekInY", "HoekInX" })]
        [InlineData("Anders", new[] { "Anders" })]
        public void Candidates_SwapsXAndY(string partName, string[] expected)
            => Assert.Equal(expected, Compair.Candidates(partName));
    }
}
