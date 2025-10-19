using DecentSilvia.Core.Common.Dto;
using Ark.Tools.Solid;

namespace DecentSilvia.Core.API.Queries
{
    public static class Ping_GetByIdQuery
    {
        public record V1 : IQuery<Ping.V1.Output?>
        {
            public int Id { get; init; }
        }
    }
}
