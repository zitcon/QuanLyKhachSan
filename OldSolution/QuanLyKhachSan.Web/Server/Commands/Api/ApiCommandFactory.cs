#region Copyright Vinahelp 2010-2024
//
// All rights are reserved. Reproduction in whole or in part, in any 
// form or by any means, electronic, mechanical or otherwise, is    
// prohibited  without the prior written consent of the copyright owner.
//
#endregion

using QuanLyKhachSan.Server.Controllers.Api;

namespace QuanLyKhachSan.Server.Commands.Api
{
    /// <summary>
    /// Factory tạo ra tất cả các Command từ một BaseApiController.
    /// Pattern: Controller dùng new ApiCommandFactory(this) → truy cập từng Command qua property.
    /// </summary>
    public class ApiCommandFactory
    {
        #region Fields

        private readonly BaseApiController _baseController;

        #endregion


        #region Constructor

        public ApiCommandFactory(BaseApiController baseController)
        {
            _baseController = baseController;
        }

        #endregion


        #region Properties

        public CustomerCommand Customer
        {
            get { return new CustomerCommand(_baseController); }
        }

        public RoomCommand Room
        {
            get { return new RoomCommand(_baseController); }
        }

        public BookingCommand Booking
        {
            get { return new BookingCommand(_baseController); }
        }

        #endregion
    }
}
