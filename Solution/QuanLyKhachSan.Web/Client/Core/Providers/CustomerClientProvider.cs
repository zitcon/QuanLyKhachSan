#region Copyright Vinahelp 2010-2024
//
// All rights are reserved. Reproduction in whole or in part, in any 
// form or by any means, electronic, mechanical or otherwise, is    
// prohibited  without the prior written consent of the copyright owner.
//
#endregion

using QuanLyKhachSan.Shared.Contracts.Records;
using QuanLyKhachSan.Shared.Contracts.Requests.Customer;
using QuanLyKhachSan.Shared.Contracts.Responses;
using Vinahelp.NetCore.Logs;

namespace QuanLyKhachSan.Client.Core.Providers
{
    /// <summary>
    /// Client Provider gọi API Khách hàng từ Blazor WASM.
    /// </summary>
    public class CustomerClientProvider : ProviderClientBase
    {
        public CustomerClientProvider(HttpClient http, WriteLog log) : base(http, log) { }

        /// <summary>Tìm kiếm khách hàng — GET api/khach-hang/danh-sach</summary>
        public async Task<ListResponse<CustomerRecord>?> DanhSachAsync(
            string searchText = "", int pageIndex = 1, int pageSize = 20)
        {
            try
            {
                string url = $"api/khach-hang/danh-sach?text={Uri.EscapeDataString(searchText ?? "")}&pageIndex={pageIndex}&pageSize={pageSize}";
                var process = new ProcessClientHelper<ListResponse<CustomerRecord>>(Http, url, Log);
                return await process.ExecuteGet();
            }
            catch (Exception ex) { Log.Error(GetType().FullName!, ex, LogType.ERROR); }
            return null;
        }

        // Aliases backward-compatible
        public Task<ListResponse<CustomerRecord>?> SearchAsync(string text = "", int page = 1, int size = 20) => DanhSachAsync(text, page, size);

        /// <summary>Thêm mới hoặc cập nhật khách hàng — POST api/khach-hang/luu</summary>
        public async Task<ResultResponse<CustomerRecord>?> LuuAsync(SaveCustomerRequest request)
        {
            try
            {
                var process = new ProcessClientHelper<ResultResponse<CustomerRecord>>(Http, "api/khach-hang/luu", Log);
                return await process.ExecutePost(request);
            }
            catch (Exception ex) { Log.Error(GetType().FullName!, ex, LogType.ERROR); }
            return null;
        }

        // Alias backward-compatible
        public Task<ResultResponse<CustomerRecord>?> SaveAsync(SaveCustomerRequest request) => LuuAsync(request);

        /// <summary>Xóa khách hàng (placeholder)</summary>
        public async Task<ResultResponse?> DeleteAsync(long customerId)
        {
            await Task.CompletedTask;
            return new ResultResponse { Success = false, Message = "Chức năng xóa khách hàng chưa được hỗ trợ." };
        }
    }
}
