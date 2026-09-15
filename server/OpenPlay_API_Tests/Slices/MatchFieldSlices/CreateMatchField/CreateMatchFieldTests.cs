using OpenPlay_API.Infrastructure.Exceptions.CustomExceptions;
using OpenPlay_API_Tests.Common;
using static OpenPlay_API_Tests.Common.GameTypeTestDataFactory;
using static OpenPlay_API_Tests.Slices.MatchFieldSlices.MatchFieldTestDataFactory;

namespace OpenPlay_API_Tests.Slices.MatchFieldSlices.CreateMatchField;

public class CreateMatchFieldTests : SliceTestBase
{
    [Fact]
    public async Task GIVEN_ValidRequest_WHEN_CreatingMatchField_THEN_CreateAndPersistMatchField()
    {
        //Arrange
        var gameType = BuildGameType();

        DbContext.GameTypes.Add(gameType);
        await DbContext.SaveChangesAsync();

        var expectedName = "Central Park Field";
        var expectedAddress = "123 Main St";
        var createMatchFieldCommand = BuildCreateMatchFieldCommand(
            name: "  Central Park Field  ",
            address: "  123 Main St  ",
            gameTypeId: gameType.GameTypeId!.Value);

        //Act
        var createdMatchField = await Sender.Send(createMatchFieldCommand);

        //Assert
        Assert.Equal(expectedName, createdMatchField.Name);
        Assert.Equal(expectedAddress, createdMatchField.Address);
        Assert.Equal(gameType.GameTypeId, createdMatchField.GameTypeId);
        Assert.NotEqual(Guid.Empty, createdMatchField.MatchFieldId);

        var persistedMatchField = DbContext.MatchFields.SingleOrDefault(mf => mf.MatchFieldId == createdMatchField.MatchFieldId);
        Assert.NotNull(persistedMatchField);
    }

    [Fact]
    public async Task GIVEN_NonExistentGameType_WHEN_CreatingMatchField_THEN_ThrowNotFoundException()
    {
        //Arrange
        var nonExistentGameTypeId = 999;
        var createMatchFieldCommand = BuildCreateMatchFieldCommand(gameTypeId: nonExistentGameTypeId);

        //Act
        var act = () => Sender.Send(createMatchFieldCommand);

        //Assert
        await Assert.ThrowsAsync<NotFoundException>(act);
    }

    [Fact]
    public async Task GIVEN_MatchFieldWithSameNameAndAddressExists_WHEN_CreatingMatchField_THEN_ThrowConflictException()
    {
        //Arrange
        var gameType = BuildGameType();
        var existingMatchField = BuildMatchField();

        DbContext.GameTypes.Add(gameType);
        DbContext.MatchFields.Add(existingMatchField);
        await DbContext.SaveChangesAsync();

        var createMatchFieldCommand = BuildCreateMatchFieldCommand(
            name: "field a",
            address: "123 ST",
            gameTypeId: gameType.GameTypeId!.Value);

        //Act
        var act = () => Sender.Send(createMatchFieldCommand);

        //Assert
        await Assert.ThrowsAsync<ConflictException>(act);
    }
}
