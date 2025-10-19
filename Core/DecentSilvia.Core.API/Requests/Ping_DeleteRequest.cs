using Ark.Tools.Solid;

namespace DecentSilvia.Core.API.Requests
{
    public static class Ping_DeleteRequest
    {
        public record V1 : IRequest<bool>
        {
            public int Id { get; init; }
        }
    }
}
