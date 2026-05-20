#region Copyright Vinahelp 2010-2024
//
// All rights are reserved. Reproduction in whole or in part, in any 
// form or by any means, electronic, mechanical or otherwise, is    
// prohibited  without the prior written consent of the copyright owner.
//
#endregion

using QuanLyKhachSan.Core.Data.EntityClasses;
using QuanLyKhachSan.Server.Controllers.Api;
using QuanLyKhachSan.Shared.Contracts.Records;
using QuanLyKhachSan.Shared.Contracts.Requests.Common;
using QuanLyKhachSan.Shared.Contracts.Requests.Room;
using QuanLyKhachSan.Shared.Contracts.Responses;
using Vinahelp.NetCore.Logs;

namespace QuanLyKhachSan.Server.Commands.Api
{
    /// <summary>
    /// Command xử lý nghiệp vụ Phòng (CRUD).
    /// </summary>
    public class RoomCommand : ApiCommandBase
    {
        #region Constructor

        public RoomCommand(BaseApiController baseController) : base(baseController)
        {
        }

        #endregion


        #region Methods

        /// <summary>
        /// Lấy toàn bộ danh sách phòng.
        /// </summary>
        public ListResponse<RoomRecord> List()
        {
            var response = new ListResponse<RoomRecord>();
            try
            {
                var collection  = Providers.Room.ListRooms(readOnly: true);
                response.Data   = collection.Select(ToRecord).ToList();
                response.TotalRecord = response.Data.Count;
            }
            catch (Exception ex)
            {
                Log.Error(GetType().FullName ?? nameof(RoomCommand), ex, LogType.ERROR);
                response.Result.Success = false;
                response.Result.Message = ex.Message;
            }
            return response;
        }

        /// <summary>
        /// Thêm mới hoặc cập nhật thông tin phòng.
        /// RoomId = 0 → thêm mới; RoomId > 0 → cập nhật.
        /// </summary>
        public ObjectResponse<RoomRecord> Save(SaveRoomRequest request)
        {
            var response = new ObjectResponse<RoomRecord>();
            try
            {
                if (request.RoomId == 0)
                {
                    // Thêm mới
                    var room = Providers.Room.CreateRoom(request.Name, request.Capacity, request.Price);
                    if (room == null)
                    {
                        response.Result.Success = false;
                        response.Result.Message = "Không thể tạo phòng mới.";
                        return response;
                    }
                    response.Data = ToRecord(room.BackingEntity);
                }
                else
                {
                    // Cập nhật
                    var entity = new RoomEntity();
                    bool found = entity.FetchUsingPK(request.RoomId);
                    if (!found)
                    {
                        response.Result.Success = false;
                        response.Result.Message = $"Không tìm thấy phòng ID={request.RoomId}.";
                        return response;
                    }

                    entity.Name     = request.Name;
                    entity.Capacity = request.Capacity;
                    entity.Price    = request.Price;

                    if (!entity.Save())
                    {
                        response.Result.Success = false;
                        response.Result.Message = "Lưu thông tin phòng thất bại.";
                        return response;
                    }
                    response.Data = ToRecord(entity);
                }
            }
            catch (Exception ex)
            {
                Log.Error(GetType().FullName ?? nameof(RoomCommand), ex, LogType.ERROR);
                response.Result.Success = false;
                response.Result.Message = ex.Message;
            }
            return response;
        }

        /// <summary>
        /// Xóa phòng theo ID.
        /// </summary>
        public ResultResponse Delete(DeleteItemRequest request)
        {
            var response = new ResultResponse();
            try
            {
                var entity = new RoomEntity();
                bool found = entity.FetchUsingPK((int)request.ItemId);
                if (!found)
                {
                    response.Success = false;
                    response.Message = $"Không tìm thấy phòng ID={request.ItemId}.";
                    return response;
                }
                if (!entity.Delete())
                {
                    response.Success = false;
                    response.Message = "Xóa phòng thất bại.";
                }
            }
            catch (Exception ex)
            {
                Log.Error(GetType().FullName ?? nameof(RoomCommand), ex, LogType.ERROR);
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }

        #endregion


        #region Private Helpers

        private static RoomRecord ToRecord(RoomEntity e) => new RoomRecord
        {
            RoomId   = e.RoomId,
            Name     = e.Name     ?? string.Empty,
            Price    = e.Price,
            Capacity = e.Capacity,
        };

        #endregion
    }
}
