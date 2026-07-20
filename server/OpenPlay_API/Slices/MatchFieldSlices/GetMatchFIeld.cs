using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OpenPlay_API.Domain.Entities;
using OpenPlay_API.Domain.Interfaces;
using OpenPlay_API.Infrastructure.Data;
using OpenPlay_API.Infrastructure.Exceptions.CustomExceptions;
using OpenPlay_API.Slices.Common;

namespace OpenPlay_API.Slices.MatchFieldSlices;

public record GetMatchFieldQuery(Guid Id) : IRequest<MatchField>;

public class GetMatchFieldHandler(OpenPlayDbContext context): IRequestHandler<GetMatchFieldQuery, MatchField>
{
    public async Task<MatchField> Handle(GetMatchFieldQuery query, CancellationToken cancellationToken)
    { 
        var matchField = await GetMatcFieldIfExists(query, cancellationToken);

        return matchField;
    }

    private async Task<MatchField> GetMatcFieldIfExists(GetMatchFieldQuery query, CancellationToken cancellationToken)
    {
        var matchField = await context.MatchFields
            .Include(mf => mf.GameType)
            .FirstOrDefaultAsync(mf => mf.MatchFieldId == query.Id, cancellationToken);

        if (matchField is null)
        {
            throw new NotFoundException($"MatchField {query.Id} not found");
        }

        return matchField;
    }
}

public class GetMatchFieldValidator : AbstractValidator<GetMatchFieldQuery>
{
    public GetMatchFieldValidator()
    {
        RuleFor(x => x.Id)
           .NotEmpty()
           .WithMessage("Invalid Match Field ID");
    }
}

public class GetMatchFieldEndpointMapper : IEndpointMapper
{
    public string RoutePrefix => Constants.MatchFieldRoutePrefix;

    public void Map(RouteGroupBuilder groupBuilder)
    {
        groupBuilder.RequireAuthorization();

        // GET /api/matchfields/{id}
        groupBuilder.MapGet("/{id}", async ([FromServices] ISender sender, Guid id, CancellationToken ct) =>
        {
            var result = await sender.Send(new GetMatchFieldQuery(id), ct);
            return TypedResults.Ok(result);
        })
        .WithName("GetMatchField")
        .WithSummary("Get a MatchField by Id")
        .WithDescription("Returns a single MatchField including its GameType")
        .Produces<MatchField>(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest)
        .Produces(StatusCodes.Status404NotFound)
        .WithTags("MatchFields");
    }
}