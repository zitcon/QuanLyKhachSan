#region Copyright Vinahelp 2010-2024
//
// All rights are reserved. Reproduction in whole or in part, in any 
// form or by any means, electronic, mechanical or otherwise, is    
// prohibited  without the prior written consent of the copyright owner.
// ===================================================================================
// Tất cả các quyền được bảo lưu. Cấm sao chép toàn bộ hoặc một phần bằng phương tiện
// điện tử, cơ khí hoặc bất kỳ hình thức sao chép nào khác mà chưa có sự chấp nhận
// của chủ sở hữu quyền tác giả.
//
#endregion


namespace Vinahelp.Common.Shared
{
    public enum DeviceType : short
    {
        Desktop = 1,
        Mobile = 2,
    }


    public enum MessageType : short
    {
        Error = 1,
        Warning = 2,
        Success = 3,
    }

    public enum ErrorCodeType : short
    {
        //https://en.wikipedia.org/wiki/List_of_HTTP_status_codes
        Exception = 1,
        DangNhapThatBai = 102,
        XacThucKhongHopLe = 103,

        BadRequest = 400,
        Unauthorized = 401
    }

    public enum UploadStatus
    {
        Waiting = 1,
        Uploading = 2,
        UploadingFailed = 3,
        Done = 4,
    }
}

