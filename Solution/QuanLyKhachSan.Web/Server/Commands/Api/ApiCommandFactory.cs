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
    public class ApiCommandFactory
    {
        private readonly BaseApiController _baseController;

        public ApiCommandFactory(BaseApiController baseController)
        {
            _baseController = baseController;
        }

        public CustomerCommand Customer => new CustomerCommand(_baseController);
        public RoomCommand Room         => new RoomCommand(_baseController);
        public BookingCommand Booking   => new BookingCommand(_baseController);
    }
}
