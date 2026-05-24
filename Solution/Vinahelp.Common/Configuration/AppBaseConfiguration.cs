using Vinahelp.NetCore.Logs;

namespace Vinahelp.Common.Configuration
{
    public interface IAppBaseConfiguration
    {
        LogCoreConfig LogConfig { get; set; }
    }

    public class AppBaseConfiguration : IAppBaseConfiguration
    {
        public LogCoreConfig LogConfig { get; set; }


        public AppBaseConfiguration()
        {

        }
    }
}

