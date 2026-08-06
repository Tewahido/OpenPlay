using OpenPlay_API.Infrastructure.Exceptions.CustomExceptions;
using OpenPlay_API_Tests.Common;
using static OpenPlay_API_Tests.Common.GameTypeTestDataFactory;
using static OpenPlay_API_Tests.Slices.MatchFieldSlices.MatchFieldTestDataFactory;

namespace OpenPlay_API_Tests.Slices.MatchFieldSlices.UpdateMatchField;

public class UpdateMatchFieldTests : SliceTestBase
{
    [Fact]
    public async Task GIVEN_ValidRequest_WHEN_UpdatingMatchField_THEN_UpdateMatchFieldProperties()
    {
        //Arrange
        var originalGameType = BuildGameType();
        var newGameType = BuildGameType(gameTypeId: 2, name: "Outdoor");
        var existingMatchField = BuildMatchField(name: "Old Name", address: "Old Address");

        DbContext.GameTypes.AddRange(originalGameType, newGameType);
        DbContext.MatchFields.Add(existingMatchField);
        await DbContext.SaveChangesAsync();

        var expectedName = "New Name";
        var expectedAddress = "New Address";
        var expectedLongitude = 5f;
        var expectedLatitude = 6f;
        var updateMatchFieldCommand = BuildUpdateMatchFieldCommand(
            existingMatchField.MatchFieldId,
            name: "  New Name  ",
            address: "  New Address  ",
            longitude: expectedLongitude,
            latitude: expectedLatitude,
            gameTypeId: newGameType.GameTypeId!.Value);

        //Act
        await Sender.Send(updateMatchFieldCommand);

        //Assert
        var updatedMatchField = DbContext.MatchFields.Single(mf => mf.MatchFieldId == existingMatchField.MatchFieldId);
        Assert.Equal(expectedName, updatedMatchField.Name);
        Assert.Equal(expectedAddress, updatedMatchField.Address);
        Assert.Equal(expectedLongitude, updatedMatchField.Longitude);
        Assert.Equal(expectedLatitude, updatedMatchField.Latitude);
        Assert.Equal(newGameType.GameTypeId, updatedMatchField.GameTypeId);
    }

    [Fact]
    public async Task GIVEN_NonExistentMatchField_WHEN_UpdatingMatchField_THEN_ThrowNotFoundException()
    {
        //Arrange
        var gameType = BuildGameType();

        DbContext.GameTypes.Add(gameType);
        await DbContext.SaveChangesAsync();

        var nonExistentMatchFieldId = Guid.NewGuid();
        var updateMatchFieldCommand = BuildUpdateMatchFieldCommand(nonExistentMatchFieldId, gameTypeId: gameType.GameTypeId!.Value);

        //Act
        var act = () => Sender.Send(updateMatchFieldCommand);

        //Assert
        await Assert.ThrowsAsync<NotFoundException>(act);
    }

    [Fact]
    public async Task GIVEN_NonExistentGameType_WHEN_UpdatingMatchField_THEN_ThrowNotFoundExceptionAndNotPersistChanges()
    {
        //Arrange
        var gameType = BuildGameType();
        var existingMatchField = BuildMatchField(name: "Old Name", address: "Old Address");

        DbContext.GameTypes.Add(gameType);
        DbContext.MatchFields.Add(existingMatchField);
        await DbContext.SaveChangesAsync();

        var nonExistentGameTypeId = 999;
        var updateMatchFieldCommand = BuildUpdateMatchFieldCommand(existingMatchField.MatchFieldId, gameTypeId: nonExistentGameTypeId);

        //Act
        var act = () => Sender.Send(updateMatchFieldCommand);

        //Assert
        await Assert.ThrowsAsync<NotFoundException>(act);

        var unchangedMatchField = DbContext.MatchFields.Single(mf => mf.MatchFieldId == existingMatchField.MatchFieldId);
        Assert.Equal(existingMatchField.Name, unchangedMatchField.Name);
        Assert.Equal(gameType.GameTypeId, unchangedMatchField.GameTypeId);
    }
}
