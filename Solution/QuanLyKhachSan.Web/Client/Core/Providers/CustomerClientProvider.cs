#region Copyright Vinahelp 2010-2024
//
// All rights are reserved. Reproduction in whole or in part, in any 
// form or by any means, electronic, mechanical or otherwise, is    
// prohibited  without the prior written consent of the copyright owner.
//
#endregion

using QuanLyKhachSan.Shared.Contracts.Records;
using QuanLyKhachSan.Shared.Contracts.Requests.Common;
using QuanLyKhachSan.Shared.Contracts.Requests.Customer;
using QuanLyKhachSan.Shared.Contracts.Responses;
using Vinahelp.NetCore.Logs;

namespace QuanLyKhachSan.Client.Core.Providers
{
    /// <summary>
    /// Client Provider gọi API Customer từ Blazor WASM.
    /// Sử dụng ProcessClientHelper để HTTP GET/POST đến Server.
    /// </summary>
    public class CustomerClientProvider : ProviderClientBase
    {
        #region Constructor

        public CustomerClientProvider(HttpClient http, WriteLog log) : base(http, log)
        {
        }

        #endregion


        #region Methods

        /// <summary>
        /// Tìm kiếm khách hàng có phân trang.
        /// GET api/customer/search?search-text=&amp;page=1&amp;page-size=20
        /// </summary>
        public async Task<ListResponse<CustomerRecord>> SearchAsync(
            string searchText = "",
            int    pageIndex  = 1,
            int    pageSize   = 20)
        {
            try
            {
                string apiCommand = $"api/customer/search?search-text={Uri.EscapeDataString(searchText ?? "")}&page={pageIndex}&page-size={pageSize}";
                var process = new ProcessClientHelper<ListResponse<CustomerRecord>>(Http, apiCommand, Log);
                return await process.ExecuteGet();
            }
            catch (Exception ex)
            {
                Log.Error(GetType().FullName, ex, LogType.ERROR);
            }
            return null;
        }

        /// <summary>
        /// Thêm mới hoặc cập nhật khách hàng.
        /// POST api/customer/save
        /// </summary>
        public async Task<ObjectResponse<CustomerRecord>> SaveAsync(SaveCustomerRequest request)
        {
            try
            {
                string apiCommand = "api/customer/save";
                var process = new ProcessClientHelper<ObjectResponse<CustomerRecord>>(Http, apiCommand, Log);
                return await process.ExecutePost(request);
            }
            catch (Exception ex)
            {
                Log.Error(GetType().FullName, ex, LogType.ERROR);
            }
            return null;
        }

        /// <summary>
        /// Xóa khách hàng.
        /// POST api/customer/delete
        /// </summary>
        public async Task<ResultResponse> DeleteAsync(long customerId)
        {
            try
            {
                var request   = new DeleteItemRequest { ItemId = customerId };
                string apiCommand = "api/customer/delete";
                var process = new ProcessClientHelper<ResultResponse>(Http, apiCommand, Log);
                return await process.ExecutePost(request);
            }
            catch (Exception ex)
            {
                Log.Error(GetType().FullName, ex, LogType.ERROR);
            }
            return null;
        }

        #endregion
    }
}
