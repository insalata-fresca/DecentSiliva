using Ark.Tools.Outbox.SqlServer;
using Ark.Tools.Sql;

namespace DecentSilvia.Core.Application.Config
{
    public interface ICoreDataContextConfig : IOutboxContextSqlConfig, ISqlContextConfig
    {
    }
}
