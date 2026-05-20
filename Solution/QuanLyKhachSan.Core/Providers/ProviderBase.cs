#region Copyright Vinahelp 2010-2024
//
// All rights are reserved. Reproduction in whole or in part, in any 
// form or by any means, electronic, mechanical or otherwise, is    
// prohibited  without the prior written consent of the copyright owner.
// ===================================================================================
// Tất cả các quyền được bảo lưu. Cấm sao chép toàn bộ hoặc một phần bằng phương tiện
// điện tử, cơ khí hoặc bất kỳ hình thức sao chép nào khác mà chưa có sự chấp nhận
// của chủ sở hữu quyền tác giả.
//
#endregion

using Vinahelp.Common;
using Vinahelp.Common.Configuration;
using Vinahelp.NetCore.Logs;

namespace QuanLyKhachSan.Core.Providers
{
    public class ProviderBase
    {
        #region Properties

        protected ProviderFactory Providers { get; set; }

        protected WriteLog Log { get; set; }

        protected IAppBaseConfiguration AppConfig { get; set; }

        protected string TransactionName
        {
            get { return $"TRANSACTION-{DateTime.Now}"; }
        }

        #endregion


        #region Constructor

        public ProviderBase(ProviderFactory providers)
        {
            Providers = providers;
            Log = providers.Log;
            AppConfig = providers.AppConfig;
        }

        #endregion


        #region Methods

        protected int CorrectPageIndex(int totalRecord, int pageIndex, int pageSize)
        {
            if (pageSize == 0)
            {
                return pageIndex;
            }

            if (totalRecord == 0)
            {
                return 1;
            }

            int totalPage = totalRecord / pageSize;
            if (totalRecord % pageSize > 0)
            {
                totalPage++;
            }

            if (pageIndex > totalPage)
            {
                pageIndex = totalPage;
            }
            return pageIndex;
        }

        #endregion
    }
}
