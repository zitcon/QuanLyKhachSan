#region Copyright Vinahelp 2010-2024
//
// All rights are reserved. Reproduction in whole or in part, in any 
// form or by any means, electronic, mechanical or otherwise, is    
// prohibited  without the prior written consent of the copyright owner.
//
#endregion

using QuanLyKhachSan.Core.Providers;
using QuanLyKhachSan.Server.Controllers.Api;
using Vinahelp.NetCore.Logs;

namespace QuanLyKhachSan.Server.Commands.Api
{
    /// <summary>
    /// Base class cho tất cả ApiCommand — wrap ProviderFactory và Log từ BaseApiController.
    /// Pattern theo GCS: Controller → ApiCommandFactory → XxxCommand → ProviderFactory.
    /// </summary>
    public class ApiCommandBase
    {
        #region Properties

        protected ProviderFactory Providers { get; set; }
        protected WriteLog        Log       { get; set; }

        #endregion


        #region Constructor

        public ApiCommandBase(BaseApiController baseController)
        {
            Providers = baseController.Providers;
            Log       = baseController.Log;
        }

        #endregion
    }
}
