using Nymb.Infrastructure.Exceptions;
using Xunit;

namespace Nymb.TestInfrastructure.Extensions;

public static class InvalidInputExceptionExtensions
{
    extension(InvalidInputException invalidInputException)
    {
        public void ShouldBe(params InvalidInputException.InvalidInput[] invalidInputs)
        {
            Assert.Equal(invalidInputs, invalidInputException.InvalidInputs);
        }
    }
}
