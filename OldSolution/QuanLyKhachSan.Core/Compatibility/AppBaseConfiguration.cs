// Compatibility shim: cung cấp BusinessBase và IAppBaseConfiguration
// để Core project build được với package Vinahelp.Common 1.0.2

namespace Vinahelp.Common.Configuration
{
    /// <summary>
    /// Shim interface cho IAppBaseConfiguration — tương thích với Vinahelp.Common 1.0.2
    /// (trong package cũ có tên IAppConfiguration).
    /// </summary>
    public interface IAppBaseConfiguration
    {
        string ConnectionString { get; }
    }

    /// <summary>
    /// Concrete implementation của IAppBaseConfiguration.
    /// </summary>
    public class AppBaseConfiguration : IAppBaseConfiguration
    {
        public string ConnectionString { get; }

        public AppBaseConfiguration(string connectionString)
        {
            ConnectionString = connectionString;
        }
    }
}
