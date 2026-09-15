using OpenPlay_API.Slices.MatchFieldSlices;
using static OpenPlay_API_Tests.Slices.MatchFieldSlices.MatchFieldTestDataFactory;

namespace OpenPlay_API_Tests.Slices.MatchFieldSlices.CreateMatchField;

public class CreateMatchFieldValidatorTests
{
    private readonly CreateMatchFieldValidator _validator = new();

    [Fact]
    public void GIVEN_ValidCommand_WHEN_Validating_THEN_ReturnNoValidationErrors()
    {
        //Arrange
        var createMatchFieldCommand = BuildCreateMatchFieldCommand();

        //Act
        var validationResult = _validator.Validate(createMatchFieldCommand);

        //Assert
        Assert.True(validationResult.IsValid);
    }

    [Fact]
    public void GIVEN_EmptyName_WHEN_Validating_THEN_ReturnValidationErrorForName()
    {
        //Arrange
        var createMatchFieldCommand = BuildCreateMatchFieldCommand(name: "");

        //Act
        var validationResult = _validator.Validate(createMatchFieldCommand);

        //Assert
        Assert.False(validationResult.IsValid);
        Assert.Contains(validationResult.Errors, error => error.PropertyName == nameof(CreateMatchFieldCommand.Name));
    }

    [Fact]
    public void GIVEN_NameExceedsMaximumLength_WHEN_Validating_THEN_ReturnValidationErrorForName()
    {
        //Arrange
        var tooLongName = new string('a', 101);
        var createMatchFieldCommand = BuildCreateMatchFieldCommand(name: tooLongName);

        //Act
        var validationResult = _validator.Validate(createMatchFieldCommand);

        //Assert
        Assert.False(validationResult.IsValid);
        Assert.Contains(validationResult.Errors, error => error.PropertyName == nameof(CreateMatchFieldCommand.Name));
    }

    [Fact]
    public void GIVEN_EmptyAddress_WHEN_Validating_THEN_ReturnValidationErrorForAddress()
    {
        //Arrange
        var createMatchFieldCommand = BuildCreateMatchFieldCommand(address: "");

        //Act
        var validationResult = _validator.Validate(createMatchFieldCommand);

        //Assert
        Assert.False(validationResult.IsValid);
        Assert.Contains(validationResult.Errors, error => error.PropertyName == nameof(CreateMatchFieldCommand.Address));
    }

    [Fact]
    public void GIVEN_AddressExceedsMaximumLength_WHEN_Validating_THEN_ReturnValidationErrorForAddress()
    {
        //Arrange
        var tooLongAddress = new string('a', 201);
        var createMatchFieldCommand = BuildCreateMatchFieldCommand(address: tooLongAddress);

        //Act
        var validationResult = _validator.Validate(createMatchFieldCommand);

        //Assert
        Assert.False(validationResult.IsValid);
        Assert.Contains(validationResult.Errors, error => error.PropertyName == nameof(CreateMatchFieldCommand.Address));
    }

    [Theory]
    [InlineData(90.1f)]
    [InlineData(-90.1f)]
    public void GIVEN_LatitudeOutOfRange_WHEN_Validating_THEN_ReturnValidationErrorForLatitude(float invalidLatitude)
    {
        //Arrange
        var createMatchFieldCommand = BuildCreateMatchFieldCommand(latitude: invalidLatitude);

        //Act
        var validationResult = _validator.Validate(createMatchFieldCommand);

        //Assert
        Assert.False(validationResult.IsValid);
        Assert.Contains(validationResult.Errors, error => error.PropertyName == nameof(CreateMatchFieldCommand.Latitude));
    }

    [Theory]
    [InlineData(180.1f)]
    [InlineData(-180.1f)]
    public void GIVEN_LongitudeOutOfRange_WHEN_Validating_THEN_ReturnValidationErrorForLongitude(float invalidLongitude)
    {
        //Arrange
        var createMatchFieldCommand = BuildCreateMatchFieldCommand(longitude: invalidLongitude);

        //Act
        var validationResult = _validator.Validate(createMatchFieldCommand);

        //Assert
        Assert.False(validationResult.IsValid);
        Assert.Contains(validationResult.Errors, error => error.PropertyName == nameof(CreateMatchFieldCommand.Longitude));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void GIVEN_GameTypeIdNotGreaterThanZero_WHEN_Validating_THEN_ReturnValidationErrorForGameTypeId(int invalidGameTypeId)
    {
        //Arrange
        var createMatchFieldCommand = BuildCreateMatchFieldCommand(gameTypeId: invalidGameTypeId);

        //Act
        var validationResult = _validator.Validate(createMatchFieldCommand);

        //Assert
        Assert.False(validationResult.IsValid);
        Assert.Contains(validationResult.Errors, error => error.PropertyName == nameof(CreateMatchFieldCommand.GameTypeId));
    }
}
