using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OpenPlay_API.Domain.Entities;
using OpenPlay_API.Domain.Interfaces;
using OpenPlay_API.Infrastructure.Data;
using OpenPlay_API.Slices.Common;

namespace OpenPlay_API.Slices.MatchFieldSlices;

public record GetAllMatchFieldsQuery : IRequest<List<MatchField>>;

public class GetAllMatchFieldsHandler(OpenPlayDbContext context)
    : IRequestHandler<GetAllMatchFieldsQuery, List<MatchField>>
{
    public async Task<List<MatchField>> Handle(GetAllMatchFieldsQuery request, CancellationToken cancellationToken)
    {
        return await context.MatchFields.Include(mf => mf.GameType).ToListAsync(cancellationToken);
    }
}

public class GetAllMatchFieldsEndpointMapper : IEndpointMapper
{
    public string RoutePrefix => Constants.MatchFieldRoutePrefix;

    public void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.RequireAuthorization();

        // GET /api/matchfields
        groupBuilder.MapGet("/", async ([FromServices] ISender sender, CancellationToken ct) =>
        {
            var result = await sender.Send(new GetAllMatchFieldsQuery(), ct);
            return TypedResults.Ok(result);
        })
        .WithName("GetMatchFields")
        .WithSummary("Get all MatchFields")
        .WithDescription("Returns all MatchFields including their GameType")
        .Produces(StatusCodes.Status200OK)
        .WithTags("MatchFields");
    }
}