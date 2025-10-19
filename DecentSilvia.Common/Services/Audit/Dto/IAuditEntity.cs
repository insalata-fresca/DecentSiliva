using System;

namespace DecentSilvia.Common.Services.Audit
{
    public interface IAuditEntity
    {
        Guid AuditId { get; }
    }
}