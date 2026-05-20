// Compatibility shim: cung cấp BusinessBase abstract class
// cho BusinessEntity<T> kế thừa.

using System.ComponentModel;

namespace QuanLyKhachSan.Core.Business
{
    /// <summary>
    /// Abstract base cho tất cả business objects trong Core.
    /// Cung cấp IsDirty, IsNew, Error abstract members.
    /// </summary>
    public abstract class BusinessBase : IDataErrorInfo
    {
        public abstract bool   IsDirty { get; }
        public abstract bool   IsNew   { get; }
        public abstract string Error   { get; }

        // IDataErrorInfo
        public string this[string columnName] => string.Empty;

        public virtual bool Save() => throw new NotImplementedException();
    }
}
