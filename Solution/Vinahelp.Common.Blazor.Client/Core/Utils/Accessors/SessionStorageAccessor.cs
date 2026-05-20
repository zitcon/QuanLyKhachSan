using Microsoft.JSInterop;
using Newtonsoft.Json;

namespace Vinahelp.Common.Blazor.Client.Core.Utils.Accessors
{
    //Lưu giá trị riêng trên mỗi tab. Refresh tab vẫn còn lưu giữ giá trị.
    public class SessionStorageAccessor : IAsyncDisposable
    {
        private Lazy<IJSObjectReference> _accessorJsRef = new();
        private readonly IJSRuntime _jsRuntime;
        string _version;

        public SessionStorageAccessor(IJSRuntime jsRuntime)
        {
            _jsRuntime = jsRuntime;
            _version = Guid.NewGuid().ToString();
        }

        public async Task<T> GetValueAsync<T>(string key) where T : class
        {
            await WaitForReference();
            T data = null;
            string json = await _accessorJsRef.Value.InvokeAsync<string>("get", key);            
            if (!String.IsNullOrEmpty(json))
            {
                try
                {
                    data = JsonConvert.DeserializeObject<T>(json);
                }
                catch { }
            }
            return data;
        }

        public async Task SetValueAsync<T>(string key, T value) where T : class
        {
            await WaitForReference();
            if(value == null)
            {
                return;
            }
            string json = JsonConvert.SerializeObject(value);
            await _accessorJsRef.Value.InvokeVoidAsync("set", key, json);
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
                string jscriptFile = $"/jscript/accessors/SessionStorageAccessor.js?v={_version}";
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



