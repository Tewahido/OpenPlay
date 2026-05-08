using MediatR;
using OpenPlay_API.Infrastructure.Data;

namespace OpenPlay_API.Slices.GameTypeSlices.DeleteGameType
{
    public record DeleteGameTypeCommand (int Id) : IRequest;
    public class DeleteGameTypeeGameTypeHandler : IRequestHandler<DeleteGameTypeCommand>
    {
        private readonly OpenPlayDbContext _context;

        public DeleteGameTypeeGameTypeHandler(OpenPlayDbContext context)
        {
            _context = context;
        }

        public async Task<Unit> Handle(DeleteGameTypeCommand request, CancellationToken cancellationToken)
        {
            var gameType = await _context.GameTypes.FindAsync([request.Id], cancellationToken);

            if (gameType != null) 
            {
                _context.GameTypes.Remove(gameType);

                await _context.SaveChangesAsync();
            }

            return Unit.Value;
        }
    }
}
