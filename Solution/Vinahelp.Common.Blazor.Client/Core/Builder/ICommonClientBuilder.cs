using Vinahelp.Common.Shared;
using Vinahelp.Common.Shared.Contracts.Records;
using Vinahelp.NetCore.Logs;

namespace Vinahelp.Common.Blazor.Client.Core.Builder
{
    public interface ICommonClientBuilder 
    {
        WriteLog Log { get; set; }

        UserRemoteRecord RemoteUser { get; set; }

        DeviceType Device { get; set; }
    }

}

