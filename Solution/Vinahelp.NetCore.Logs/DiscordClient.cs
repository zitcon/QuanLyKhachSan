using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Vinahelp.NetCore.Logs
{
    public class DiscordClient
    {
        #region Fields

        private HttpClient _client;

        #endregion


        #region Constructors

        public DiscordClient()
        {
            _client = new HttpClient();
         }

        #endregion


        #region Public Methods

        public Task PostMessage(string webhooksUrl, string botName, string appName, string description, string colorStr = null)
        {
            int? color = null;
            if (!String.IsNullOrEmpty(colorStr)) 
            {
                color = int.Parse(colorStr, NumberStyles.HexNumber);
            }

            BlockText blockText = new BlockText();
            blockText.title = appName;
            blockText.description = description;
            blockText.color = color; ;


            PayloadDiscord payload = new PayloadDiscord();
            payload.username = botName;
            payload.embeds.Add(blockText);

            var jsonPayload = JsonConvert.SerializeObject(payload);
            var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

            return _client.PostAsync(webhooksUrl, content);
        }


        //public void PostMessage(string username, string title, string text, string color = null)
        //{
        //    int col = int.Parse("FF0000", NumberStyles.HexNumber);


        //    var payload = new
        //    {
        //        content = "Message content ```diff\n- Dòng màu đỏ```\n```diff\n+ Dòng màu xanh```\ndiff\n- Màu đỏ diff\n+ Màu xanh",
        //        username = "Custom Username",
        //        embeds = new[]
        //        {
        //                new
        //                {
        //                    title = "Tiêu đề",
        //                    description = "Mô tả",
        //                    color = col, //5811111,
        //                    fields = new[]
        //                    {
        //                        new { name = "Field 1", value = "Giá trị 1", inline = true },
        //                        new { name = "Field 2", value = "Giá trị 2", inline = true }
        //                    }
        //                }
        //            }
        //    };

        //    var jsonPayload = JsonConvert.SerializeObject(payload);
        //    var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

        //    await client.PostAsync("https://discordapp.com/api/webhooks/1357411701045072202/Zq7JcDR7mA33O6LHtbv-UNgA05cidDT8Md7DggABkSrj_e-QiV2liaAv8_g7BsVK0h9-", content);
        //}


        #endregion



        public class PayloadDiscord
        {
            public string username { get; set; }
            public List<BlockText> embeds { get; set; }

            public PayloadDiscord()
            {
                embeds = new List<BlockText>();
            }
        }

        public class BlockText
        {
            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public string title { get; set; }

            public string description { get; set; }

            [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
            public int? color { get; set; }
        }
    }
}
  

