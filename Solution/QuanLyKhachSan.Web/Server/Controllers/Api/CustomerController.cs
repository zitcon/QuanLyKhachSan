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
using QuanLyKhachSan.Shared.Contracts.Requests.Customer;
using Vinahelp.NetCore.Logs;

namespace QuanLyKhachSan.Server.Controllers.Api
{
    [ApiController]
    [Route("api/khach-hang")]
    public class CustomerController : BaseApiController
    {
        public CustomerController(IAppBuilder appBuilder) : base(appBuilder) { }

        [HttpGet("danh-sach")]
        public IActionResult DanhSachKhachHang([FromQuery] string? text, [FromQuery] int pageIndex = 1, [FromQuery] int pageSize = 20)
        {
            try
            {
                var cmd = new ApiCommandFactory(this);
                return Ok(cmd.Customer.DanhSachKhachHang(text, pageIndex, pageSize));
            }
            catch (Exception ex)
            {
                Log.Error(HttpContext.Request.Path, ex, LogType.ERROR);
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost("luu")]
        public IActionResult LuuKhachHang([FromBody] SaveCustomerRequest request)
        {
            try
            {
                var cmd = new ApiCommandFactory(this);
                return Ok(cmd.Customer.LuuKhachHang(request));
            }
            catch (Exception ex)
            {
                Log.Error(HttpContext.Request.Path, ex, LogType.ERROR);
                return StatusCode(500, ex.Message);
            }
        }
    }
}
