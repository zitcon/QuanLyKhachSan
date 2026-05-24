#region Copyright Vinahelp 2010-2024
//
// All rights are reserved. Reproduction in whole or in part, in any 
// form or by any means, electronic, mechanical or otherwise, is    
// prohibited  without the prior written consent of the copyright owner.
//
#endregion

using Microsoft.AspNetCore.Mvc;
using QuanLyKhachSan.Server.Commands.Api;
using QuanLyKhachSan.Server.Core.Builder;
using QuanLyKhachSan.Shared.Contracts.Requests.Room;
using Vinahelp.NetCore.Logs;

namespace QuanLyKhachSan.Server.Controllers.Api
{
    [ApiController]
    [Route("api/phong")]
    public class RoomController : BaseApiController
    {
        public RoomController(IAppBuilder appBuilder) : base(appBuilder) { }

        [HttpGet("danh-sach")]
        public IActionResult DanhSachPhong()
        {
            try
            {
                var cmd = new ApiCommandFactory(this);
                return Ok(cmd.Room.DanhSachPhong());
            }
            catch (Exception ex)
            {
                Log.Error(HttpContext.Request.Path, ex, LogType.ERROR);
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost("luu")]
        public IActionResult LuuPhong([FromBody] SaveRoomRequest request)
        {
            try
            {
                var cmd = new ApiCommandFactory(this);
                return Ok(cmd.Room.LuuPhong(request));
            }
            catch (Exception ex)
            {
                Log.Error(HttpContext.Request.Path, ex, LogType.ERROR);
                return StatusCode(500, ex.Message);
            }
        }
    }
}
