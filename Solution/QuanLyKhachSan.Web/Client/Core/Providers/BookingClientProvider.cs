#region Copyright Vinahelp 2010-2024
//
// All rights are reserved. Reproduction in whole or in part, in any 
// form or by any means, electronic, mechanical or otherwise, is    
// prohibited  without the prior written consent of the copyright owner.
//
#endregion

using QuanLyKhachSan.Shared.Contracts.Records;
using QuanLyKhachSan.Shared.Contracts.Requests.Booking;
using QuanLyKhachSan.Shared.Contracts.Responses;
using Vinahelp.NetCore.Logs;

namespace QuanLyKhachSan.Client.Core.Providers
{
    /// <summary>
    /// Client Provider gọi API Đặt phòng từ Blazor WASM.
    /// </summary>
    public class BookingClientProvider : ProviderClientBase
    {
        public BookingClientProvider(HttpClient http, WriteLog log) : base(http, log) { }

        /// <summary>Lấy danh sách đặt phòng — GET api/dat-phong/danh-sach</summary>
        public async Task<ListResponse<BookingRecord>?> DanhSachAsync()
        {
            try
            {
                var process = new ProcessClientHelper<ListResponse<BookingRecord>>(Http, "api/dat-phong/danh-sach", Log);
                return await process.ExecuteGet();
            }
            catch (Exception ex) { Log.Error(GetType().FullName!, ex, LogType.ERROR); }
            return null;
        }

        // Alias backward-compatible
        public Task<ListResponse<BookingRecord>?> ListAsync() => DanhSachAsync();

        /// <summary>Đặt phòng — POST api/dat-phong/dat-phong</summary>
        public async Task<ResultResponse<BookingRecord>?> DatPhongAsync(BookRoomRequest request)
        {
            try
            {
                var process = new ProcessClientHelper<ResultResponse<BookingRecord>>(Http, "api/dat-phong/dat-phong", Log);
                return await process.ExecutePost(request);
            }
            catch (Exception ex) { Log.Error(GetType().FullName!, ex, LogType.ERROR); }
            return null;
        }

        // Alias backward-compatible
        public Task<ResultResponse<BookingRecord>?> BookRoomAsync(BookRoomRequest request) => DatPhongAsync(request);

        /// <summary>Gộp phòng — POST api/dat-phong/gop-phong</summary>
        public async Task<ResultResponse?> GopPhongAsync(MergeRoomRequest request)
        {
            try
            {
                var process = new ProcessClientHelper<ResultResponse>(Http, "api/dat-phong/gop-phong", Log);
                return await process.ExecutePost(request);
            }
            catch (Exception ex) { Log.Error(GetType().FullName!, ex, LogType.ERROR); }
            return null;
        }

        // Alias backward-compatible
        public Task<ResultResponse?> MergeRoomAsync(MergeRoomRequest request) => GopPhongAsync(request);

        /// <summary>Tách phòng — POST api/dat-phong/tach-phong</summary>
        public async Task<ResultResponse<BookingRecord>?> TachPhongAsync(SplitRoomRequest request)
        {
            try
            {
                var process = new ProcessClientHelper<ResultResponse<BookingRecord>>(Http, "api/dat-phong/tach-phong", Log);
                return await process.ExecutePost(request);
            }
            catch (Exception ex) { Log.Error(GetType().FullName!, ex, LogType.ERROR); }
            return null;
        }

        // Alias backward-compatible
        public Task<ResultResponse<BookingRecord>?> SplitRoomAsync(SplitRoomRequest request) => TachPhongAsync(request);
    }
}
