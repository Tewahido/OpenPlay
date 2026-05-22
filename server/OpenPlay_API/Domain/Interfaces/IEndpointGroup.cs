namespace OpenPlay_API.Domain.Interfaces
{
    public interface IEndpointGroup
    {
        static virtual string? RoutePrefix => null;

        void Map(RouteGroupBuilder groupBuilder);
    }
}
