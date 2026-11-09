using Nymb.Infrastructure;
using Xunit;

namespace Nymb.TestInfrastructure.Extensions;

public static class SourceSpanExtensions
{
    extension(SourceSpan actualSpan)
    {
        public SourceSpan ShouldBe(SourceSpan expectedSpan)
        {
            Assert.Equal(
                FormatPosition("Start", expectedSpan.Start),
                FormatPosition("Start", actualSpan.Start));

            Assert.Equal(
                FormatPosition("End", expectedSpan.End),
                FormatPosition("End", actualSpan.End));

            return actualSpan;
        }
    }

    private static string FormatPosition(string name, SourcePosition position) =>
        $"{name}(index={position.CharIndex}, line={position.Line}, column={position.Column})";
}
