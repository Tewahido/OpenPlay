namespace OpenPlay_API.Slices.Common
{
    public interface IEndpointGroup
    {
        static virtual string? RoutePrefix => null;

        void Map(RouteGroupBuilder groupBuilder);
    }
}
