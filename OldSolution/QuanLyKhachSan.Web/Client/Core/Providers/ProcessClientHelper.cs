#region Copyright Vinahelp 2010-2024
//
// All rights are reserved. Reproduction in whole or in part, in any 
// form or by any means, electronic, mechanical or otherwise, is    
// prohibited  without the prior written consent of the copyright owner.
//
#endregion

using Newtonsoft.Json;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using Vinahelp.NetCore.Logs;

namespace QuanLyKhachSan.Client.Core.Providers
{
    /// <summary>
    /// Helper class cho Client Providers gọi HTTP đến Server API.
    /// Sử dụng Newtonsoft.Json để deserialize response.
    /// Code mẫu theo chuẩn GCS: gs://ai_coder_bucket/quan-ly-trong-trot/.../ProcessClientHelper.txt
    /// </summary>
    public class ProcessClientHelper<T> where T : class
    {
        private HttpClient Client { get; set; }

        private WriteLog Log { get; set; }

        private string _commandApi { get; set; }

        public ProcessClientHelper(HttpClient client, string commandApi, WriteLog log)
        {
            Client      = client;
            _commandApi = commandApi;
            Log         = log;
        }

        public async Task<T> ExecuteGet()
        {
            Task<HttpResponseMessage> task = Client.GetAsync(_commandApi);
            return await ProcessResponse(task);
        }

        public async Task<T> ExecutePost(object request)
        {
            var requestJson    = JsonConvert.SerializeObject(request);
            StringContent requestContent = new StringContent(requestJson, Encoding.UTF8, "application/json");
            Task<HttpResponseMessage> task = Client.PostAsJsonAsync(_commandApi, request);
            return await ProcessResponse(task);
        }

        private async Task<T> ProcessResponse(Task<HttpResponseMessage> task)
        {
            T response = null;

            try
            {
                HttpResponseMessage httpResponse = await task;
                if (httpResponse.StatusCode != HttpStatusCode.OK)
                {
                    string errorMsg = $"Gọi API: {Client.BaseAddress}{_commandApi}. HttpResponse.StatusCode=`{(int)httpResponse.StatusCode}-{httpResponse.StatusCode}`";
                    Log.Error(errorMsg, LogType.ERROR);
                    return response;
                }
                string dataJson = await httpResponse.Content.ReadAsStringAsync();
                response = JsonConvert.DeserializeObject<T>(dataJson);
            }
            catch
            {
                LogType typeError = LogType.ERROR;
                string exMsg = string.Empty;
                if (task.Exception != null)
                {
                    exMsg = task.Exception.Message;
                }
                else
                {
                    if (task.Status == TaskStatus.Canceled)
                    {
                        exMsg = $"Hủy lệnh gọi API vì vượt quá thời gian timeout {Client.Timeout.TotalSeconds} giây";
                        typeError = LogType.WARNING;
                    }
                }
                string errorMsg = string.Format($"Lỗi gọi API {Client.BaseAddress}{_commandApi}. TaskStatus: `{task.Status}`. Message: `{exMsg}`");
                Log.Error(errorMsg, typeError);
            }
            return response;
        }
    }
}
