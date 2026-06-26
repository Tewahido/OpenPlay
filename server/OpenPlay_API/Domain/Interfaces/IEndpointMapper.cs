namespace OpenPlay_API.Domain.Interfaces
{
    public interface IEndpointMapper
    {
        string RoutePrefix { get; }

        void Map(RouteGroupBuilder groupBuilder);
    }
}
