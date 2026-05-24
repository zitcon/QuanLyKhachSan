using Vinahelp.NetCore.Logs;

namespace Vinahelp.Common.Blazor.Client.Core.Builder.Configuration
{
    public interface ICommonClientConfig
    {
        LogCoreConfig LogConfig { get; set; }
    }
}

