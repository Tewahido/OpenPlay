using OpenPlay_API.Slices.MatchFieldSlices;

namespace OpenPlay_API_Tests.Slices.MatchFieldSlices.GetMatchField;

public class GetMatchFieldValidatorTests
{
    private readonly GetMatchFieldValidator _validator = new();

    [Fact]
    public void GIVEN_ValidId_WHEN_Validating_THEN_ReturnNoValidationErrors()
    {
        //Arrange
        var getMatchFieldQuery = new GetMatchFieldQuery(Guid.NewGuid());

        //Act
        var validationResult = _validator.Validate(getMatchFieldQuery);

        //Assert
        Assert.True(validationResult.IsValid);
    }

    [Fact]
    public void GIVEN_EmptyId_WHEN_Validating_THEN_ReturnValidationErrorForId()
    {
        //Arrange
        var getMatchFieldQuery = new GetMatchFieldQuery(Guid.Empty);

        //Act
        var validationResult = _validator.Validate(getMatchFieldQuery);

        //Assert
        Assert.False(validationResult.IsValid);
        Assert.Contains(validationResult.Errors, error => error.PropertyName == nameof(GetMatchFieldQuery.Id));
    }
}
