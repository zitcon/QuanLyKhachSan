#region Copyright Vinahelp 2010-2024
//
// All rights are reserved. Reproduction in whole or in part, in any 
// form or by any means, electronic, mechanical or otherwise, is    
// prohibited  without the prior written consent of the copyright owner.
//
#endregion

using Microsoft.Extensions.Caching.Memory;
using QuanLyKhachSan.Core.Providers;
using QuanLyKhachSan.Server.Core.Config;
using Vinahelp.NetCore.Logs;

namespace QuanLyKhachSan.Server.Core.Builder
{
    public interface IAppBuilder
    {
        ProviderFactory Providers { get; set; }
        AppKhachSanConfig AppConfig { get; set; }
        MemoryCache MemoryCache { get; set; }
        WriteLog Log { get; set; }
    }

    public class AppBuilder : IAppBuilder
    {
        public ProviderFactory Providers { get; set; }
        public AppKhachSanConfig AppConfig { get; set; }
        public MemoryCache MemoryCache { get; set; }
        public WriteLog Log { get; set; }

        public AppBuilder(AppKhachSanConfig config, MemoryCache memoryCache, WriteLog log)
        {
            AppConfig   = config;
            MemoryCache = memoryCache;
            Log         = log;
            Providers   = new ProviderFactory(config, memoryCache, log);
        }
    }
}
