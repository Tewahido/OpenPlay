using OpenPlay_API.Domain.Entities;

namespace OpenPlay_API_Tests.Common;

public static class GameTypeTestDataFactory
{
    public static GameType BuildGameType(int? gameTypeId = 1, string name = "Indoor")
    {
        return new GameType
        {
            GameTypeId = gameTypeId,
            Name = name
        };
    }
}
