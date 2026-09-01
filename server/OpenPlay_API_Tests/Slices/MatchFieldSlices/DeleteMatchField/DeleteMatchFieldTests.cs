using OpenPlay_API.Infrastructure.Exceptions.CustomExceptions;
using OpenPlay_API.Slices.MatchFieldSlices;
using OpenPlay_API_Tests.Common;
using static OpenPlay_API_Tests.Common.GameTypeTestDataFactory;
using static OpenPlay_API_Tests.Slices.MatchFieldSlices.MatchFieldTestDataFactory;

namespace OpenPlay_API_Tests.Slices.MatchFieldSlices.DeleteMatchField;

public class DeleteMatchFieldTests : SliceTestBase
{
    [Fact]
    public async Task GIVEN_ExistingMatchField_WHEN_DeletingMatchField_THEN_RemoveMatchFieldFromContext()
    {
        //Arrange
        var gameType = BuildGameType();
        var existingMatchField = BuildMatchField();

        DbContext.GameTypes.Add(gameType);
        DbContext.MatchFields.Add(existingMatchField);
        await DbContext.SaveChangesAsync();

        var deleteMatchFieldCommand = new DeleteMatchFieldCommand(existingMatchField.MatchFieldId);

        //Act
        await Sender.Send(deleteMatchFieldCommand);

        //Assert
        Assert.Empty(DbContext.MatchFields);
    }

    [Fact]
    public async Task GIVEN_NonExistentMatchField_WHEN_DeletingMatchField_THEN_ThrowNotFoundException()
    {
        //Arrange
        var nonExistentMatchFieldId = Guid.NewGuid();
        var deleteMatchFieldCommand = new DeleteMatchFieldCommand(nonExistentMatchFieldId);

        //Act
        var act = () => Sender.Send(deleteMatchFieldCommand);

        //Assert
        await Assert.ThrowsAsync<NotFoundException>(act);
    }
}
