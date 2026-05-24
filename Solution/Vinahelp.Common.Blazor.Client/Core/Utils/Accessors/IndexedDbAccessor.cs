using Microsoft.JSInterop;
using System;

namespace Vinahelp.Common.Blazor.Client.Core.Utils.Accessors
{
    //Giá trị được lưu có tác dụng trên tất cả tab. Tắt browser xong mở lại vẫn lấy được giá trị đã lưu trước đó. Mở Browser khác không có tác dụng với giá trị đã lưu.
    //Giá trị được lưu theo từng DB riêng nếu có định nghĩa trong code js
    public class IndexedDbAccessor : IAsyncDisposable
    {
        private Lazy<IJSObjectReference> _accessorJsRef = new();
        private readonly IJSRuntime _jsRuntime;
        string _version;

        public IndexedDbAccessor(IJSRuntime jsRuntime)
        {
            _jsRuntime = jsRuntime;
            _version = Guid.NewGuid().ToString();
        }

        public async Task InitializeAsync()
        {
            await WaitForReference();
            await _accessorJsRef.Value.InvokeVoidAsync("initialize");
        }

        public async Task<T> GetValueAsync<T>(string collectionName, int id)
        {
            await WaitForReference();
            var result = await _accessorJsRef.Value.InvokeAsync<T>("get", collectionName, id);

            return result;
        }

        public async Task SetValueAsync<T>(string collectionName, T value)
        {
            await WaitForReference();
            await _accessorJsRef.Value.InvokeVoidAsync("set", collectionName, value);
        }

        private async Task WaitForReference()
        {
            if (_accessorJsRef.IsValueCreated is false)
            {
                string jscriptFile = $"/jscript/accessors/IndexedDbAccessor.js?v={_version}";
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


