using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using OpenPlay_API.Infrastructure.Data;

namespace OpenPlay_API_Tests.Common;

public class SliceTestBase
{
    protected readonly ISender Sender;
    protected readonly OpenPlayDbContext DbContext;
    private string InMemoryDbName = $"OpenPlayDb_{Guid.NewGuid().ToString()}";

    public SliceTestBase()
    {
        var services = new ServiceCollection();

        services.AddDbContext<OpenPlayDbContext>(options =>
        {
            options.UseInMemoryDatabase(InMemoryDbName);
        });

        services.AddMediatR(typeof(OpenPlayDbContext).Assembly);

        var provider = services.BuildServiceProvider();

        Sender = provider.GetRequiredService<ISender>();
        DbContext = provider.GetRequiredService<OpenPlayDbContext>();
    }
    
}
