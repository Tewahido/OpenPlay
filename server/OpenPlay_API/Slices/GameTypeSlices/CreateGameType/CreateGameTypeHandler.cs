using OpenPlay_API.Infrastructure.Data;
using OpenPlay_API.Domain.Entities;

namespace OpenPlay_API.Slices.GameTypeSlices.CreateGameType
{
    public class CreateGameTypeHandler
    {
        private readonly OpenPlayDbContext _context;

        public CreateGameTypeHandler(OpenPlayDbContext context)
        {
            _context = context;
        }

        public async Task Handle(string name = null!)
        {
            var gameType = new GameType
            {
                Name = name,
            };
        } 
    }
}
