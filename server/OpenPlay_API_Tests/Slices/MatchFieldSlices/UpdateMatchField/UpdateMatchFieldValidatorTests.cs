using OpenPlay_API.Slices.MatchFieldSlices;
using static OpenPlay_API_Tests.Slices.MatchFieldSlices.MatchFieldTestDataFactory;

namespace OpenPlay_API_Tests.Slices.MatchFieldSlices.UpdateMatchField;

public class UpdateMatchFieldValidatorTests
{
    private readonly UpdateMatchFieldValidator _validator = new();

    [Fact]
    public void GIVEN_ValidCommand_WHEN_Validating_THEN_ReturnNoValidationErrors()
    {
        //Arrange
        var updateMatchFieldCommand = BuildUpdateMatchFieldCommand(Guid.NewGuid());

        //Act
        var validationResult = _validator.Validate(updateMatchFieldCommand);

        //Assert
        Assert.True(validationResult.IsValid);
    }

    [Fact]
    public void GIVEN_EmptyName_WHEN_Validating_THEN_ReturnValidationErrorForName()
    {
        //Arrange
        var updateMatchFieldCommand = BuildUpdateMatchFieldCommand(Guid.NewGuid(), name: "");

        //Act
        var validationResult = _validator.Validate(updateMatchFieldCommand);

        //Assert
        Assert.False(validationResult.IsValid);
        Assert.Contains(validationResult.Errors, error => error.PropertyName == nameof(UpdateMatchFieldCommand.Name));
    }

    [Fact]
    public void GIVEN_NameExceedsMaximumLength_WHEN_Validating_THEN_ReturnValidationErrorForName()
    {
        //Arrange
        var tooLongName = new string('a', 101);
        var updateMatchFieldCommand = BuildUpdateMatchFieldCommand(Guid.NewGuid(), name: tooLongName);

        //Act
        var validationResult = _validator.Validate(updateMatchFieldCommand);

        //Assert
        Assert.False(validationResult.IsValid);
        Assert.Contains(validationResult.Errors, error => error.PropertyName == nameof(UpdateMatchFieldCommand.Name));
    }

    [Fact]
    public void GIVEN_EmptyAddress_WHEN_Validating_THEN_ReturnValidationErrorForAddress()
    {
        //Arrange
        var updateMatchFieldCommand = BuildUpdateMatchFieldCommand(Guid.NewGuid(), address: "");

        //Act
        var validationResult = _validator.Validate(updateMatchFieldCommand);

        //Assert
        Assert.False(validationResult.IsValid);
        Assert.Contains(validationResult.Errors, error => error.PropertyName == nameof(UpdateMatchFieldCommand.Address));
    }

    [Fact]
    public void GIVEN_AddressExceedsMaximumLength_WHEN_Validating_THEN_ReturnValidationErrorForAddress()
    {
        //Arrange
        var tooLongAddress = new string('a', 201);
        var updateMatchFieldCommand = BuildUpdateMatchFieldCommand(Guid.NewGuid(), address: tooLongAddress);

        //Act
        var validationResult = _validator.Validate(updateMatchFieldCommand);

        //Assert
        Assert.False(validationResult.IsValid);
        Assert.Contains(validationResult.Errors, error => error.PropertyName == nameof(UpdateMatchFieldCommand.Address));
    }

    [Theory]
    [InlineData(90.1f)]
    [InlineData(-90.1f)]
    public void GIVEN_LatitudeOutOfRange_WHEN_Validating_THEN_ReturnValidationErrorForLatitude(float invalidLatitude)
    {
        //Arrange
        var updateMatchFieldCommand = BuildUpdateMatchFieldCommand(Guid.NewGuid(), latitude: invalidLatitude);

        //Act
        var validationResult = _validator.Validate(updateMatchFieldCommand);

        //Assert
        Assert.False(validationResult.IsValid);
        Assert.Contains(validationResult.Errors, error => error.PropertyName == nameof(UpdateMatchFieldCommand.Latitude));
    }

    [Theory]
    [InlineData(180.1f)]
    [InlineData(-180.1f)]
    public void GIVEN_LongitudeOutOfRange_WHEN_Validating_THEN_ReturnValidationErrorForLongitude(float invalidLongitude)
    {
        //Arrange
        var updateMatchFieldCommand = BuildUpdateMatchFieldCommand(Guid.NewGuid(), longitude: invalidLongitude);

        //Act
        var validationResult = _validator.Validate(updateMatchFieldCommand);

        //Assert
        Assert.False(validationResult.IsValid);
        Assert.Contains(validationResult.Errors, error => error.PropertyName == nameof(UpdateMatchFieldCommand.Longitude));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void GIVEN_GameTypeIdNotGreaterThanZero_WHEN_Validating_THEN_ReturnValidationErrorForGameTypeId(int invalidGameTypeId)
    {
        //Arrange
        var updateMatchFieldCommand = BuildUpdateMatchFieldCommand(Guid.NewGuid(), gameTypeId: invalidGameTypeId);

        //Act
        var validationResult = _validator.Validate(updateMatchFieldCommand);

        //Assert
        Assert.False(validationResult.IsValid);
        Assert.Contains(validationResult.Errors, error => error.PropertyName == nameof(UpdateMatchFieldCommand.GameTypeId));
    }
}
