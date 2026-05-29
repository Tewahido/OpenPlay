namespace OpenPlay_API.Domain.Interfaces
{
    public interface IEndpointGroup
    {
        string RoutePrefix { get; }

        void Map(RouteGroupBuilder groupBuilder);
    }
}
