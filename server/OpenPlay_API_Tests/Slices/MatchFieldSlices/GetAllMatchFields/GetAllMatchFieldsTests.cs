using OpenPlay_API.Slices.MatchFieldSlices;
using OpenPlay_API_Tests.Common;
using static OpenPlay_API_Tests.Common.GameTypeTestDataFactory;
using static OpenPlay_API_Tests.Slices.MatchFieldSlices.MatchFieldTestDataFactory;

namespace OpenPlay_API_Tests.Slices.MatchFieldSlices.GetAllMatchFields;

public class GetAllMatchFieldsTests : SliceTestBase
{
    [Fact]
    public async Task GIVEN_NoMatchFields_WHEN_GettingAllMatchFields_THEN_ReturnEmptyList()
    {
        //Arrange
        var getAllMatchFieldsQuery = new GetAllMatchFieldsQuery();

        //Act
        var matchFields = await Sender.Send(getAllMatchFieldsQuery);

        //Assert
        Assert.Empty(matchFields);
    }

    [Fact]
    public async Task GIVEN_MatchFieldsExist_WHEN_GettingAllMatchFields_THEN_ReturnAllWithGameTypeIncluded()
    {
        //Arrange
        var gameType = BuildGameType();
        var firstMatchField = BuildMatchField(name: "Field A", address: "123 St");
        var secondMatchField = BuildMatchField(name: "Field B", address: "456 St", latitude: 2, longitude: 2);

        DbContext.GameTypes.Add(gameType);
        DbContext.MatchFields.AddRange(firstMatchField, secondMatchField);
        await DbContext.SaveChangesAsync();

        var getAllMatchFieldsQuery = new GetAllMatchFieldsQuery();

        //Act
        var matchFields = await Sender.Send(getAllMatchFieldsQuery);

        //Assert
        Assert.Equal(2, matchFields.Count);
        Assert.All(matchFields, mf => Assert.Equal(gameType.Name, mf.GameType.Name));
    }
}
