#region Copyright Vinahelp 2010-2024
//
// All rights are reserved. Reproduction in whole or in part, in any 
// form or by any means, electronic, mechanical or otherwise, is    
// prohibited  without the prior written consent of the copyright owner.
//
#endregion

using Microsoft.AspNetCore.Mvc;
using QuanLyKhachSan.Server.Core.Builder;
using QuanLyKhachSan.Server.Models;
using Wangkanai.Detection.Services;

namespace QuanLyKhachSan.Server.Controllers.Mvc
{
    public class HomeController : BaseController
    {
        public HomeController(IAppBuilder appBuilder, IDetectionService detection) 
            : base(appBuilder, detection) { }

        /// <summary>
        /// Entry point cho Blazor WASM Client — trả về ClientIndex.cshtml
        /// (fallback route cho tất cả non-API requests).
        /// </summary>
        public IActionResult ClientIndex()
        {
            HomeViewModel viewModel = new HomeViewModel();
            viewModel.DeviceType = DeviceType;
            return View("~/Views/Home/ClientIndex.cshtml", viewModel);
        }
    }
}
