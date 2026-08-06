using OpenPlay_API.Slices.MatchFieldSlices;
using static OpenPlay_API_Tests.Slices.MatchFieldSlices.MatchFieldTestDataFactory;

namespace OpenPlay_API_Tests.Slices.MatchFieldSlices.DeleteMatchField;

public class DeleteMatchFieldValidatorTests
{
    private readonly DeleteGameTypeValidator _validator = new();

    [Fact]
    public void GIVEN_ValidId_WHEN_Validating_THEN_ReturnNoValidationErrors()
    {
        //Arrange
        var deleteMatchFieldCommand = BuildDeleteMatchFieldCommand(Guid.NewGuid());

        //Act
        var validationResult = _validator.Validate(deleteMatchFieldCommand);

        //Assert
        Assert.True(validationResult.IsValid);
    }

    [Fact]
    public void GIVEN_EmptyId_WHEN_Validating_THEN_ReturnValidationErrorForId()
    {
        //Arrange
        var deleteMatchFieldCommand = BuildDeleteMatchFieldCommand(Guid.Empty);

        //Act
        var validationResult = _validator.Validate(deleteMatchFieldCommand);

        //Assert
        Assert.False(validationResult.IsValid);
        Assert.Contains(validationResult.Errors, error => error.PropertyName == nameof(DeleteMatchFieldCommand.Id));
    }
}
