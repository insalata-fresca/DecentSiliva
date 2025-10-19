using DecentSilvia.Common.Services.Audit;
using DecentSilvia.Core.Common.Enum;
using Ark.Tools.Core;
using Ark.Tools.Solid;

namespace DecentSilvia.Core.API.Queries
{
    public static class Audit_GetQuery
    {
        public record V1
            : AuditQueryDto.V1<AuditKind>
            , IQuery<PagedResult<AuditDto<AuditKind>>>
        {
        }
    }
}
