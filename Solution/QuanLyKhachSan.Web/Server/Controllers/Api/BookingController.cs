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
using QuanLyKhachSan.Shared.Contracts.Requests.Booking;
using Vinahelp.NetCore.Logs;

namespace QuanLyKhachSan.Server.Controllers.Api
{
    [ApiController]
    [Route("api/dat-phong")]
    public class BookingController : BaseApiController
    {
        public BookingController(IAppBuilder appBuilder) : base(appBuilder) { }

        [HttpGet("danh-sach")]
        public IActionResult DanhSachDatPhong()
        {
            try
            {
                var cmd = new ApiCommandFactory(this);
                return Ok(cmd.Booking.DanhSachDatPhong());
            }
            catch (Exception ex)
            {
                Log.Error(HttpContext.Request.Path, ex, LogType.ERROR);
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost("dat-phong")]
        public IActionResult DatPhong([FromBody] BookRoomRequest request)
        {
            try
            {
                var cmd = new ApiCommandFactory(this);
                return Ok(cmd.Booking.DatPhong(request));
            }
            catch (Exception ex)
            {
                Log.Error(HttpContext.Request.Path, ex, LogType.ERROR);
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost("gop-phong")]
        public IActionResult GopPhong([FromBody] MergeRoomRequest request)
        {
            try
            {
                var cmd = new ApiCommandFactory(this);
                return Ok(cmd.Booking.GopPhong(request.SourceRoomId, request.TargetRoomId));
            }
            catch (Exception ex)
            {
                Log.Error(HttpContext.Request.Path, ex, LogType.ERROR);
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost("tach-phong")]
        public IActionResult TachPhong([FromBody] SplitRoomRequest request)
        {
            try
            {
                var cmd = new ApiCommandFactory(this);
                return Ok(cmd.Booking.TachPhong(request.BookingId, request.NewRoomId));
            }
            catch (Exception ex)
            {
                Log.Error(HttpContext.Request.Path, ex, LogType.ERROR);
                return StatusCode(500, ex.Message);
            }
        }
    }
}
