using DecentSilvia.Common.Services.Audit;
using DecentSilvia.Common.Services.Audit.Dto;
using DecentSilvia.Core.API.Queries;
using DecentSilvia.Core.Application.DAL;
using DecentSilvia.Core.Common.Dto;
using DecentSilvia.Core.Common.Enum;
using Ark.Tools.Core;
using Ark.Tools.Solid;

using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DecentSilvia.Core.Application.Handlers.Queries
{
    public class Audit_GetChangesQueryHandler : IQueryHandler<Audit_GetChangesQuery.V1, IAuditRecordReturn<IAuditEntity>>
    {
        private readonly ICoreDataContextFactory _dataContext;

        public Audit_GetChangesQueryHandler(ICoreDataContextFactory dataContext)
        {
            _dataContext = dataContext;
        }

        public IAuditRecordReturn<IAuditEntity> Execute(Audit_GetChangesQuery.V1 query)
        {
            return ExecuteAsync(query).ConfigureAwait(true).GetAwaiter().GetResult();
        }

        public async Task<IAuditRecordReturn<IAuditEntity>> ExecuteAsync(Audit_GetChangesQuery.V1 query, CancellationToken ctk = default)
        {
            await using var ctx = await _dataContext.CreateAsync(ctk);

            var (records, count) = await ctx.ReadAuditByFilterAsync(new Audit_GetQuery.V1 { AuditIds = [query.AuditId] }, ctk);

            if (count == 0)
                throw new EntityNotFoundException($"Audit with AuditId {query.AuditId} not found");

            var audit = records.Single();

            switch (audit.Kind)
            {
                //Implement audit here....

                case AuditKind.Ping:
                    return AuditRecordReturn.V1<Ping.V1.Output>.From(
                        (await ctx.ReadPingAuditAsync(query.AuditId, ctk))!
                    );

                default:
                    throw new NotSupportedException($"AuditKind {audit.Kind} is not supported");
            }
        }
    }
}
