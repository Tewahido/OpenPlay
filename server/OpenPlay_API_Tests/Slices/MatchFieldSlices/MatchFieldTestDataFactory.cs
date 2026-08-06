using OpenPlay_API.Domain.Entities;
using OpenPlay_API.Slices.MatchFieldSlices;

namespace OpenPlay_API_Tests.Slices.MatchFieldSlices;

public static class MatchFieldTestDataFactory
{
    public static MatchField BuildMatchField(
        Guid? matchFieldId = null,
        string name = "Field A",
        string address = "123 St",
        float latitude = 1,
        float longitude = 1,
        int gameTypeId = 1)
    {
        return new MatchField
        {
            MatchFieldId = matchFieldId ?? Guid.NewGuid(),
            Name = name,
            Address = address,
            Latitude = latitude,
            Longitude = longitude,
            GameTypeId = gameTypeId
        };
    }

    public static CreateMatchFieldCommand BuildCreateMatchFieldCommand(
        string name = "Central Park Field",
        float longitude = 10.5f,
        float latitude = 20.5f,
        string address = "123 Main St",
        int gameTypeId = 1)
    {
        return new CreateMatchFieldCommand(name, longitude, latitude, address, gameTypeId);
    }

    public static UpdateMatchFieldCommand BuildUpdateMatchFieldCommand(
        Guid id,
        string name = "New Name",
        float longitude = 5,
        float latitude = 6,
        string address = "New Address",
        int gameTypeId = 1)
    {
        return new UpdateMatchFieldCommand(id, name, longitude, latitude, address, gameTypeId);
    }

    public static DeleteMatchFieldCommand BuildDeleteMatchFieldCommand(Guid id)
    {
        return new DeleteMatchFieldCommand(id);
    }

    public static GetMatchFieldQuery BuildGetMatchFieldQuery(Guid id)
    {
        return new GetMatchFieldQuery(id);
    }

    public static GetAllMatchFieldsQuery BuildGetAllMatchFieldsQuery()
    {
        return new GetAllMatchFieldsQuery();
    }
}
