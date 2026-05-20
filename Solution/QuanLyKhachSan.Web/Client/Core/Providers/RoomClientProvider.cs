#region Copyright Vinahelp 2010-2024
//
// All rights are reserved. Reproduction in whole or in part, in any 
// form or by any means, electronic, mechanical or otherwise, is    
// prohibited  without the prior written consent of the copyright owner.
//
#endregion

using QuanLyKhachSan.Shared.Contracts.Records;
using QuanLyKhachSan.Shared.Contracts.Requests.Room;
using QuanLyKhachSan.Shared.Contracts.Responses;
using Vinahelp.NetCore.Logs;

namespace QuanLyKhachSan.Client.Core.Providers
{
    /// <summary>
    /// Client Provider gọi API Phòng từ Blazor WASM.
    /// </summary>
    public class RoomClientProvider : ProviderClientBase
    {
        public RoomClientProvider(HttpClient http, WriteLog log) : base(http, log) { }

        /// <summary>Lấy danh sách tất cả phòng — GET api/phong/danh-sach</summary>
        public async Task<ListResponse<RoomRecord>?> DanhSachAsync()
        {
            try
            {
                var process = new ProcessClientHelper<ListResponse<RoomRecord>>(Http, "api/phong/danh-sach", Log);
                return await process.ExecuteGet();
            }
            catch (Exception ex) { Log.Error(GetType().FullName!, ex, LogType.ERROR); }
            return null;
        }

        // Alias backward-compatible
        public Task<ListResponse<RoomRecord>?> ListAsync() => DanhSachAsync();

        /// <summary>Thêm mới hoặc cập nhật phòng — POST api/phong/luu</summary>
        public async Task<ResultResponse<RoomRecord>?> LuuAsync(SaveRoomRequest request)
        {
            try
            {
                var process = new ProcessClientHelper<ResultResponse<RoomRecord>>(Http, "api/phong/luu", Log);
                return await process.ExecutePost(request);
            }
            catch (Exception ex) { Log.Error(GetType().FullName!, ex, LogType.ERROR); }
            return null;
        }

        // Alias backward-compatible
        public Task<ResultResponse<RoomRecord>?> SaveAsync(SaveRoomRequest request) => LuuAsync(request);

        /// <summary>Xóa phòng (nếu server hỗ trợ)</summary>
        public async Task<ResultResponse?> DeleteAsync(int roomId)
        {
            // Placeholder — chưa có endpoint xóa phòng trên server
            await Task.CompletedTask;
            return new ResultResponse { Success = false, Message = "Chức năng xóa phòng chưa được hỗ trợ." };
        }
    }
}
