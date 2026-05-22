using MediatR;
using Microsoft.EntityFrameworkCore;
using OpenPlay_API.Domain.Entities;
using OpenPlay_API.Infrastructure.Data;

namespace OpenPlay_API.Slices.GameTypeSlices.GetGameTypes;

public record GetGameTypesQuery : IRequest<List<GameType>>;
public class GetGameTypesHandler : IRequestHandler<GetGameTypesQuery, List<GameType>>
{
    private OpenPlayDbContext _context;

    public GetGameTypesHandler(OpenPlayDbContext context)
    {
        _context = context;
    }

    public async Task<List<GameType>> Handle(GetGameTypesQuery request, CancellationToken cancellationToken)
    {
        return await _context.GameTypes.ToListAsync(cancellationToken);
    }
}
