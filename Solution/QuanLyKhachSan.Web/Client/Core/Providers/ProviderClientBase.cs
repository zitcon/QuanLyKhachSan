#region Copyright Vinahelp 2010-2024
//
// All rights are reserved. Reproduction in whole or in part, in any 
// form or by any means, electronic, mechanical or otherwise, is    
// prohibited  without the prior written consent of the copyright owner.
//
#endregion

using Vinahelp.NetCore.Logs;

namespace QuanLyKhachSan.Client.Core.Providers
{
    /// <summary>
    /// Base class cho tất cả Client Providers.
    /// Chứa HttpClient và WriteLog được inject từ DI.
    /// </summary>
    public class ProviderClientBase
    {
        protected HttpClient Http { get; set; }
        protected WriteLog   Log  { get; set; }

        public ProviderClientBase(HttpClient http, WriteLog log)
        {
            Http = http;
            Log  = log;
        }
    }
}
