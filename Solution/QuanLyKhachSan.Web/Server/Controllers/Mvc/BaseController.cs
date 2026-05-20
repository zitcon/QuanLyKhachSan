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
using Wangkanai.Detection.Models;
using Wangkanai.Detection.Services;

namespace QuanLyKhachSan.Server.Controllers.Mvc
{
    public class BaseController : Controller
    {
        protected IDetectionService Detection { get; set; }
        protected Device DeviceType { get; set; }

        public IAppBuilder Builder { get; set; }
        public AppKhachSanConfig AppConfig { get; set; }
        public WriteLog Log { get; set; }

        public BaseController(IAppBuilder appBuilder, IDetectionService detection)
        {
            Builder   = appBuilder;
            Log       = appBuilder.Log;
            AppConfig = appBuilder.AppConfig;
            Detection = detection;
            DeviceType = detection.Device.Type;
        }
    }
}
