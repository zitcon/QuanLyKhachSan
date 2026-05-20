#region Copyright Vinahelp 2010-2024
//
// All rights are reserved. Reproduction in whole or in part, in any 
// form or by any means, electronic, mechanical or otherwise, is    
// prohibited  without the prior written consent of the copyright owner.
//
#endregion

using Microsoft.AspNetCore.Mvc;
using QuanLyKhachSan.Core.Providers;
using QuanLyKhachSan.Server.Commands.Api;
using QuanLyKhachSan.Shared.Contracts.Records;
using QuanLyKhachSan.Shared.Contracts.Requests.Common;
using QuanLyKhachSan.Shared.Contracts.Requests.Room;
using QuanLyKhachSan.Shared.Contracts.Responses;
using Vinahelp.NetCore.Logs;

namespace QuanLyKhachSan.Server.Controllers.Api
{
    [ApiController]
    [Route("api/room")]
    public class RoomController : BaseApiController
    {
        public RoomController(ProviderFactory providers, WriteLog log)
            : base(providers, log)
        {
        }


        /// <summary>
        /// GET api/room/list
        /// Lấy toàn bộ danh sách phòng.
        /// </summary>
        [HttpGet]
        [Route("list")]
        public ListResponse<RoomRecord> List()
        {
            var response = new ListResponse<RoomRecord>();
            try
            {
                var command = new ApiCommandFactory(this);
                response = command.Room.List();
            }
            catch (Exception ex)
            {
                Log.Error(nameof(RoomController), ex, LogType.ERROR);
                response.Result.Success = false;
                response.Result.Message = ex.Message;
            }
            return response;
        }


        /// <summary>
        /// POST api/room/save
        /// Thêm mới (RoomId=0) hoặc cập nhật (RoomId>0) phòng.
        /// </summary>
        [HttpPost]
        [Route("save")]
        public ObjectResponse<RoomRecord> Save([FromBody] SaveRoomRequest request)
        {
            var response = new ObjectResponse<RoomRecord>();
            try
            {
                var command = new ApiCommandFactory(this);
                response = command.Room.Save(request);
            }
            catch (Exception ex)
            {
                Log.Error(nameof(RoomController), ex, LogType.ERROR);
                response.Result.Success = false;
                response.Result.Message = ex.Message;
            }
            return response;
        }


        /// <summary>
        /// POST api/room/delete
        /// Xóa phòng theo ItemId.
        /// </summary>
        [HttpPost]
        [Route("delete")]
        public ResultResponse Delete([FromBody] DeleteItemRequest request)
        {
            var response = new ResultResponse();
            try
            {
                var command = new ApiCommandFactory(this);
                response = command.Room.Delete(request);
            }
            catch (Exception ex)
            {
                Log.Error(nameof(RoomController), ex, LogType.ERROR);
                response.Success = false;
                response.Message = ex.Message;
            }
            return response;
        }
    }
}
