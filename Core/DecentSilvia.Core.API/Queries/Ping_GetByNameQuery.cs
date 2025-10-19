using DecentSilvia.Core.Common.Dto;
using Ark.Tools.Solid;

namespace DecentSilvia.Core.API.Queries
{
    public static class Ping_GetByNameQuery
    {
        public record V1 : IQuery<Ping.V1.Output>
        {
            public string? Name { get; init; }
        }
    }
}
