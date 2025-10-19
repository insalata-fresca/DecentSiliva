using DecentSilvia.Common.Services.FileStorageService;

namespace DecentSilvia.Core.Application.Config
{
    public interface IApiHostConfig
        : IRebusBusConfig
        , ICoreDataContextConfig
        , ICoreConfig
        , IFileStorageServiceConfig
    {
        string? SwaggerClientId { get; }
    }
}
