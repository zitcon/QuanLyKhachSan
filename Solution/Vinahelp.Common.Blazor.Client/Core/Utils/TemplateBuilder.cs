namespace Vinahelp.Common.Blazor.Client.Core.Utils
{
    /// <summary>
    /// Stub TemplateBuilder — NVelocity không dùng trong QuanLyKhachSan.
    /// Dùng string replacement đơn giản.
    /// </summary>
    public class TemplateBuilder
    {
        public static string GeneratedTemplateContent(string template, Dictionary<string, object> data, string logTab)
        {
            if (data == null || string.IsNullOrEmpty(template)) return template ?? string.Empty;

            foreach (var kv in data)
            {
                template = template.Replace($"${kv.Key}", kv.Value?.ToString() ?? string.Empty);
            }
            return template;
        }
    }
}
