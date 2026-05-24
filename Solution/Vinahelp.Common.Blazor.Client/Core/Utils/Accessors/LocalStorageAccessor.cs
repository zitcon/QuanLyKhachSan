using Microsoft.JSInterop;

namespace Vinahelp.Common.Blazor.Client.Core.Utils.Accessors
{
    //Giá trị được lưu có tác dụng trên tất cả tab. Tắt browser xong mở lại vẫn lấy được giá trị đã lưu trước đó. Mở Browser khác không có tác dụng với giá trị đã lưu

    public class LocalStorageAccessor : IAsyncDisposable
    {
        private Lazy<IJSObjectReference> _accessorJsRef = new();
        private readonly IJSRuntime _jsRuntime;
        string _version;

        public LocalStorageAccessor(IJSRuntime jsRuntime)
        {
            _jsRuntime = jsRuntime;
            _version = Guid.NewGuid().ToString();
        }

        public async Task<T> GetValueAsync<T>(string key)
        {
            await WaitForReference();
            var result = await _accessorJsRef.Value.InvokeAsync<T>("get", key);

            return result;
        }

        public async Task SetValueAsync<T>(string key, T value)
        {
            await WaitForReference();
            await _accessorJsRef.Value.InvokeVoidAsync("set", key, value);
        }

        public async Task Clear()
        {
            await WaitForReference();
            await _accessorJsRef.Value.InvokeVoidAsync("clear");
        }

        public async Task RemoveAsync(string key)
        {
            await WaitForReference();
            await _accessorJsRef.Value.InvokeVoidAsync("remove", key);
        }

        private async Task WaitForReference()
        {
            if (_accessorJsRef.IsValueCreated is false)
            {
                string jscriptFile = $"/jscript/accessors/LocalStorageAccessor.js?v={_version}";
                _accessorJsRef = new(await _jsRuntime.InvokeAsync<IJSObjectReference>("import", jscriptFile));
            }
        }

        public async ValueTask DisposeAsync()
        {
            if (_accessorJsRef.IsValueCreated)
            {
                await _accessorJsRef.Value.DisposeAsync();
            }
        }
    }
}



