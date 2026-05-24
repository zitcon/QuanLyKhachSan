#region Copyright Vinahelp 2010-2024
//
// All rights are reserved. Reproduction in whole or in part, in any 
// form or by any means, electronic, mechanical or otherwise, is    
// prohibited  without the prior written consent of the copyright owner.
//
#endregion

using QuanLyKhachSan.Core.Business;
using QuanLyKhachSan.Server.Controllers.Api;
using QuanLyKhachSan.Shared.Contracts.Records;
using QuanLyKhachSan.Shared.Contracts.Requests.Room;
using QuanLyKhachSan.Shared.Contracts.Responses;
using Vinahelp.NetCore.Logs;

namespace QuanLyKhachSan.Server.Commands.Api
{
    public class RoomCommand : ApiCommandBase
    {
        public RoomCommand(BaseApiController baseController) : base(baseController) { }

        public ListResponse<RoomRecord> DanhSachPhong()
        {
            var response = new ListResponse<RoomRecord>();
            try
            {
                var col = Providers.Room.ListRooms(readOnly: true);
                var data = new List<RoomRecord>();
                foreach (var entity in col)
                {
                    var r = new Room(Providers, entity);
                    data.Add(new RoomRecord
                    {
                        RoomId   = r.RoomId,
                        Name     = r.Name,
                        Capacity = r.Capacity,
                        Price    = r.Price,
                    });
                }
                response.Data           = data;
                response.TotalRecord    = data.Count;
                response.Result.Success = true;
            }
            catch (Exception ex)
            {
                Log.Error(nameof(DanhSachPhong), ex, LogType.ERROR);
                response.Result.Success = false;
                response.Result.Message = ex.Message;
            }
            return response;
        }

        public ResultResponse<RoomRecord> LuuPhong(SaveRoomRequest request)
        {
            var response = new ResultResponse<RoomRecord>();
            try
            {
                Room room;

                if (request.RoomId == 0)
                {
                    // Thêm mới — gọi CreateRoom
                    room = Providers.Room.CreateRoom(request.Name, request.Capacity, request.Price);
                }
                else
                {
                    // Cập nhật
                    room = Providers.Room.GetById(request.RoomId);
                    if (room == null)
                    {
                        response.Result.Success = false;
                        response.Result.Message = "Không tìm thấy phòng.";
                        return response;
                    }
                    room.Name     = request.Name;
                    room.Capacity = request.Capacity;
                    room.Price    = request.Price;
                    room.Save();
                }

                if (room != null)
                {
                    response.Object         = new RoomRecord { RoomId = room.RoomId, Name = room.Name, Capacity = room.Capacity, Price = room.Price };
                    response.Result.Success = true;
                }
                else
                {
                    response.Result.Success = false;
                    response.Result.Message = "Không thể lưu phòng.";
                }
            }
            catch (Exception ex)
            {
                Log.Error(nameof(LuuPhong), ex, LogType.ERROR);
                response.Result.Success = false;
                response.Result.Message = ex.Message;
            }
            return response;
        }
    }
}
