using DecentSilvia.Core.Common.Dto;
using Ark.Tools.Solid;

namespace DecentSilvia.Core.API.Requests
{
    public static class Ping_CreateAndSendMsgRequest
    {
        public record V1 : IRequest<Ping.V1.Output>
        {
            public Ping.V1.Create? Data { get; init; }
        }
    }
}
