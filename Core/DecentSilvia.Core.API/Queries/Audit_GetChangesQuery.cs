using DecentSilvia.Common.Services.Audit;
using DecentSilvia.Common.Services.Audit.Dto;
using Ark.Tools.Solid;

namespace DecentSilvia.Core.API.Queries
{
    public static class Audit_GetChangesQuery
    {
        public record V1
            : AuditChangesQueryDto.V1
            , IQuery<IAuditRecordReturn<IAuditEntity>>
        {
        }
    }
}
