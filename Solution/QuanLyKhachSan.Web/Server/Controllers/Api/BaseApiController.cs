#region Copyright Vinahelp 2010-2024
//
// All rights are reserved. Reproduction in whole or in part, in any 
// form or by any means, electronic, mechanical or otherwise, is    
// prohibited  without the prior written consent of the copyright owner.
//
#endregion

using Microsoft.AspNetCore.Mvc;
using QuanLyKhachSan.Core.Providers;
using Vinahelp.NetCore.Logs;

namespace QuanLyKhachSan.Server.Controllers.Api
{
    /// <summary>
    /// Base controller cho tất cả API Controllers của QuanLyKhachSan.
    /// Inject ProviderFactory và WriteLog trực tiếp qua DI.
    /// </summary>
    public class BaseApiController : ControllerBase
    {
        public ProviderFactory Providers { get; set; }
        public WriteLog        Log       { get; set; }

        public BaseApiController(ProviderFactory providers, WriteLog log)
        {
            Providers = providers;
            Log       = log;
        }
    }
}
