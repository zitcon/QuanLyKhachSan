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
    /// Client Provider gọi API Booking từ Blazor WASM.
    /// </summary>
    public class BookingClientProvider : ProviderClientBase
    {
        #region Constructor

        public BookingClientProvider(HttpClient http, WriteLog log) : base(http, log)
        {
        }

        #endregion


        #region Methods

        /// <summary>
        /// Lấy danh sách các booking đang hoạt động.
        /// GET api/booking/list
        /// </summary>
        public async Task<ListResponse<BookingRecord>> ListAsync()
        {
            try
            {
                string apiCommand = "api/booking/list";
                var process = new ProcessClientHelper<ListResponse<BookingRecord>>(Http, apiCommand, Log);
                return await process.ExecuteGet();
            }
            catch (Exception ex)
            {
                Log.Error(GetType().FullName, ex, LogType.ERROR);
            }
            return null;
        }

        /// <summary>
        /// Đặt phòng cho một khách hàng.
        /// POST api/booking/book
        /// </summary>
        public async Task<ObjectResponse<BookingRecord>> BookRoomAsync(BookRoomRequest request)
        {
            try
            {
                string apiCommand = "api/booking/book";
                var process = new ProcessClientHelper<ObjectResponse<BookingRecord>>(Http, apiCommand, Log);
                return await process.ExecutePost(request);
            }
            catch (Exception ex)
            {
                Log.Error(GetType().FullName, ex, LogType.ERROR);
            }
            return null;
        }

        /// <summary>
        /// Gộp phòng.
        /// POST api/booking/merge
        /// </summary>
        public async Task<ResultResponse> MergeRoomAsync(MergeRoomRequest request)
        {
            try
            {
                string apiCommand = "api/booking/merge";
                var process = new ProcessClientHelper<ResultResponse>(Http, apiCommand, Log);
                return await process.ExecutePost(request);
            }
            catch (Exception ex)
            {
                Log.Error(GetType().FullName, ex, LogType.ERROR);
            }
            return null;
        }

        /// <summary>
        /// Tách phòng.
        /// POST api/booking/split
        /// </summary>
        public async Task<ObjectResponse<BookingRecord>> SplitRoomAsync(SplitRoomRequest request)
        {
            try
            {
                string apiCommand = "api/booking/split";
                var process = new ProcessClientHelper<ObjectResponse<BookingRecord>>(Http, apiCommand, Log);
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
