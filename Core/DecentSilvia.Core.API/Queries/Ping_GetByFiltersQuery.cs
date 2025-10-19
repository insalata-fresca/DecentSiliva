using DecentSilvia.Core.Common.Dto;
using Ark.Tools.Core;
using Ark.Tools.Solid;

namespace DecentSilvia.Core.API.Queries
{
    public static class Ping_GetByFiltersQuery
    {
        public record V1 : PingSearchQueryDto.V1, IQuery<PagedResult<Ping.V1.Output>>
        {
        }
    }
}
