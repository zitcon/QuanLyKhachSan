#region Copyright Vinahelp 2010-2024
//
// All rights are reserved. Reproduction in whole or in part, in any 
// form or by any means, electronic, mechanical or otherwise, is    
// prohibited  without the prior written consent of the copyright owner.
//
#endregion

using Newtonsoft.Json;
using QuanLyKhachSan.Core.Providers;
using QuanLyKhachSan.Server.Controllers.Api;
using QuanLyKhachSan.Server.Core.Builder;
using QuanLyKhachSan.Server.Core.Config;
using Vinahelp.NetCore.Logs;

namespace QuanLyKhachSan.Server.Commands.Api
{
    public class ApiCommandBase
    {
        #region Properties

        protected IAppBuilder Builder { get; set; }
        protected ProviderFactory Providers => Builder.Providers;
        protected WriteLog Log => Builder.Log;
        protected AppKhachSanConfig AppConfig => Builder.AppConfig;
        protected HttpContext Context { get; set; }

        #endregion


        #region Constructor

        public ApiCommandBase(BaseApiController baseController)
        {
            Builder = baseController.Builder;
            Context = baseController.HttpContext;
        }

        #endregion
    }
}
