using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OpenPlay_API.Domain.Entities;
using OpenPlay_API.Domain.Interfaces;
using OpenPlay_API.Infrastructure.Data;
using OpenPlay_API.Slices.Common;

namespace OpenPlay_API.Slices.GameTypeSlices;

public record GetGameTypesQuery : IRequest<List<GameType>>;
public class GetGameTypesHandler(OpenPlayDbContext context) : IRequestHandler<GetGameTypesQuery, List<GameType>>
{
    public async Task<List<GameType>> Handle(GetGameTypesQuery request, CancellationToken cancellationToken)
    {
        return await context.GameTypes.ToListAsync(cancellationToken);
    }
}

public class GetGameTypesEndpointMapper : IEndpointMapper
{
    public string RoutePrefix => Constants.GameTypeRoutePrefix;

    public void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.RequireAuthorization();

        // GET /api/gametypes
        groupBuilder.MapGet("/", async ([FromServices] ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(new GetGameTypesQuery(), ct);
            return TypedResults.Ok(result);
        })
        .WithName("GetGameTypes")
        .WithSummary("Get all existing GameTypes")
        .WithDescription("Gets all the existing GameTypes")
        .Produces(StatusCodes.Status200OK)
        .WithTags("GameTypes"); ;
    }
}