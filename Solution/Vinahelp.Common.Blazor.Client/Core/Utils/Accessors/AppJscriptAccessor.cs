using Microsoft.JSInterop;
using Vinahelp.Common.Shared.Contracts;
using Vinahelp.Common.Shared.Contracts.Requests;

namespace Vinahelp.Common.Blazor.Client.Core.Utils.Accessors
{
    public class AppJscriptAccessor : IAsyncDisposable
    {

        #region Fields

        private Lazy<IJSObjectReference> _accessorJsRef = new();
        private readonly IJSRuntime _jsRuntime;
        string _version;

        #endregion


        #region Constructors

        public AppJscriptAccessor(IJSRuntime jsRuntime)
        {
            _jsRuntime = jsRuntime;
            _version = Guid.NewGuid().ToString();
        }

        #endregion




        #region Methods

        public async Task<WindowDimension> GetWindowDimensionsAsync()
        {
            await WaitForReference();
            var result = await _accessorJsRef.Value.InvokeAsync<WindowDimension>("getWindowDimensions");
            return result;
        }

        public async Task<bool> GoBackPage()
        {
            await WaitForReference();
            bool result = await _accessorJsRef.Value.InvokeAsync<bool>("goBackPage");
            return result;
        }


        public async Task TrackUserInfo(TrackUserInfoRequest track)
        {
            await WaitForReference();
            await _accessorJsRef.Value.InvokeVoidAsync("trackUserInfo", track);
        }


        public async Task CopyText(string text)
        {
            await WaitForReference();
            await _accessorJsRef.Value.InvokeVoidAsync("copyText", text);
        }


        public async Task UnregisterService()
        {
            await WaitForReference();
            await _accessorJsRef.Value.InvokeVoidAsync("unregisterService");
        }


        public async Task InitPvCapNhatTin(int maxLengthTitle)
        {
            await WaitForReference();
            await _accessorJsRef.Value.InvokeVoidAsync("initPvCapNhanTin", maxLengthTitle);
        }


        public async Task DownloadFile(string fileName, string urlDownLoadFile)
        {
            await WaitForReference();

            HttpClient clientHttp = new HttpClient();
            var response = await clientHttp.GetAsync(urlDownLoadFile);
            response.EnsureSuccessStatusCode();
            var fileBytes = await response.Content.ReadAsByteArrayAsync();
            await _accessorJsRef.Value.InvokeVoidAsync("downloadFile", fileName, Convert.ToBase64String(fileBytes));
        }


        public async Task DownloadFileFromBase64String(string fileName, byte[] fileBytes)
        {
            await WaitForReference();
            await _accessorJsRef.Value.InvokeVoidAsync("downloadFile", fileName, Convert.ToBase64String(fileBytes));
        }


        public async Task WebDataRock(object reportData)
        {
            await WaitForReference();
            await _accessorJsRef.Value.InvokeVoidAsync("webDataRock", reportData);
        }

        public async Task GetIframeTranslate(object dotNet)
        {
            await WaitForReference();
            await _accessorJsRef.Value.InvokeVoidAsync("getIframeTranslate", dotNet);
        }

        public async Task InitFireBaseCloudMessage(Object dotNetObjectReference) 
        {
            await WaitForReference();
            await _accessorJsRef.Value.InvokeVoidAsync("initFireBaseCloudMessage", dotNetObjectReference);
        }

        public async ValueTask DisposeAsync()
        {
            if (_accessorJsRef.IsValueCreated)
            {
                await _accessorJsRef.Value.DisposeAsync();
            }
        }

        #endregion



        #region Helper Methods

        private async Task WaitForReference()
        {
            if (_accessorJsRef.IsValueCreated is false)
            {
                string jscriptFile = $"/jscript/accessors/AppJsAccessor.js?v={_version}";
                _accessorJsRef = new(await _jsRuntime.InvokeAsync<IJSObjectReference>("import", jscriptFile));
            }
        }

        #endregion
    }
}



