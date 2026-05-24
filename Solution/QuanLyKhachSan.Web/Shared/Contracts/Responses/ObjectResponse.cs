#region Copyright Vinahelp 2010-2024
//
// All rights are reserved. Reproduction in whole or in part, in any 
// form or by any means, electronic, mechanical or otherwise, is    
// prohibited  without the prior written consent of the copyright owner.
//
#endregion

namespace QuanLyKhachSan.Shared.Contracts.Responses
{
    /// <summary>
    /// Response trả về một đối tượng T duy nhất.
    /// </summary>
    public class ObjectResponse<T> where T : class
    {
        public ResultResponse Result { get; set; } = new ResultResponse();
        public T?             Data   { get; set; }
    }
}
