#region Copyright Vinahelp 2010-2024
//
// All rights are reserved. Reproduction in whole or in part, in any 
// form or by any means, electronic, mechanical or otherwise, is    
// prohibited  without the prior written consent of the copyright owner.
//
#endregion

using QuanLyKhachSan.Shared.Contracts.Records;
using QuanLyKhachSan.Shared.Contracts.Requests.Common;
using QuanLyKhachSan.Shared.Contracts.Requests.Room;
using QuanLyKhachSan.Shared.Contracts.Responses;
using Vinahelp.NetCore.Logs;

namespace QuanLyKhachSan.Client.Core.Providers
{
    /// <summary>
    /// Client Provider gọi API Room từ Blazor WASM.
    /// </summary>
    public class RoomClientProvider : ProviderClientBase
    {
        #region Constructor

        public RoomClientProvider(HttpClient http, WriteLog log) : base(http, log)
        {
        }

        #endregion


        #region Methods

        /// <summary>
        /// Lấy toàn bộ danh sách phòng.
        /// GET api/room/list
        /// </summary>
        public async Task<ListResponse<RoomRecord>> ListAsync()
        {
            try
            {
                string apiCommand = "api/room/list";
                var process = new ProcessClientHelper<ListResponse<RoomRecord>>(Http, apiCommand, Log);
                return await process.ExecuteGet();
            }
            catch (Exception ex)
            {
                Log.Error(GetType().FullName, ex, LogType.ERROR);
            }
            return null;
        }

        /// <summary>
        /// Thêm mới hoặc cập nhật phòng.
        /// POST api/room/save
        /// </summary>
        public async Task<ObjectResponse<RoomRecord>> SaveAsync(SaveRoomRequest request)
        {
            try
            {
                string apiCommand = "api/room/save";
                var process = new ProcessClientHelper<ObjectResponse<RoomRecord>>(Http, apiCommand, Log);
                return await process.ExecutePost(request);
            }
            catch (Exception ex)
            {
                Log.Error(GetType().FullName, ex, LogType.ERROR);
            }
            return null;
        }

        /// <summary>
        /// Xóa phòng.
        /// POST api/room/delete
        /// </summary>
        public async Task<ResultResponse> DeleteAsync(int roomId)
        {
            try
            {
                var request   = new DeleteItemRequest { ItemId = roomId };
                string apiCommand = "api/room/delete";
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
