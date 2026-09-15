using OpenPlay_API.Infrastructure.Exceptions.CustomExceptions;
using OpenPlay_API.Slices.MatchFieldSlices;
using OpenPlay_API_Tests.Common;
using static OpenPlay_API_Tests.Common.GameTypeTestDataFactory;
using static OpenPlay_API_Tests.Slices.MatchFieldSlices.MatchFieldTestDataFactory;

namespace OpenPlay_API_Tests.Slices.MatchFieldSlices.GetMatchField;

public class GetMatchFieldTests : SliceTestBase
{
    [Fact]
    public async Task GIVEN_ExistingMatchField_WHEN_GettingMatchField_THEN_ReturnMatchFieldWithGameType()
    {
        //Arrange
        var gameType = BuildGameType();
        var existingMatchField = BuildMatchField();

        DbContext.GameTypes.Add(gameType);
        DbContext.MatchFields.Add(existingMatchField);
        await DbContext.SaveChangesAsync();

        var getMatchFieldQuery = new GetMatchFieldQuery(existingMatchField.MatchFieldId);

        //Act
        var retrievedMatchField = await Sender.Send(getMatchFieldQuery);

        //Assert
        Assert.Equal(existingMatchField.MatchFieldId, retrievedMatchField.MatchFieldId);
        Assert.Equal(gameType.Name, retrievedMatchField.GameType.Name);
    }

    [Fact]
    public async Task GIVEN_NonExistentMatchField_WHEN_GettingMatchField_THEN_ThrowNotFoundException()
    {
        //Arrange
        var nonExistentMatchFieldId = Guid.NewGuid();
        var getMatchFieldQuery = new GetMatchFieldQuery(nonExistentMatchFieldId);

        //Act
        var act = () => Sender.Send(getMatchFieldQuery);

        //Assert
        await Assert.ThrowsAsync<NotFoundException>(act);
    }
}
