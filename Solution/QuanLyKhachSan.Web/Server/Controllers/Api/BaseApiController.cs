#region Copyright Vinahelp 2010-2024
//
// All rights are reserved. Reproduction in whole or in part, in any 
// form or by any means, electronic, mechanical or otherwise, is    
// prohibited  without the prior written consent of the copyright owner.
//
#endregion

using Microsoft.AspNetCore.Mvc;
using QuanLyKhachSan.Server.Core.Builder;
using QuanLyKhachSan.Server.Core.Config;
using Vinahelp.NetCore.Logs;

namespace QuanLyKhachSan.Server.Controllers.Api
{
    public class BaseApiController : ControllerBase
    {
        public IAppBuilder Builder { get; set; }
        public AppKhachSanConfig AppConfig { get; set; }
        public WriteLog Log { get; set; }

        public BaseApiController(IAppBuilder appBuilder)
        {
            Builder   = appBuilder;
            Log       = appBuilder.Log;
            AppConfig = appBuilder.AppConfig;
        }
    }
}
