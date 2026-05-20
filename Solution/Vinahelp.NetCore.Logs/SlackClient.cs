using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Vinahelp.NetCore.Logs
{
    //A simple C# class to post messages to a Slack channel  
    //Note: This class uses the Newtonsoft Json.NET serializer available via NuGet  
    public class SlackClient
    {
        #region Fields

        private readonly Uri _uri;
        private readonly Encoding _encoding = new UTF8Encoding();

        #endregion


        #region Constructors

        public SlackClient(string urlWithAccessToken)
        {
            _uri = new Uri(urlWithAccessToken);
        }

        #endregion


        #region Public Methods

        //Post a message using simple strings  
        public void PostMessage(string text, string username = null, string channel = null)
        {
            var payload = new Payload()
            {
                Channel = channel,
                Username = username,
                Text = text
            };
            PostMessage(payload);
        }

        //Post a message using a Payload object  
        public Task PostMessage(Payload payload)
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            ServicePointManager.SecurityProtocol =
                SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;

            string payloadJson = JsonConvert.SerializeObject(payload);

            var con = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("payload", payloadJson)
            });

            HttpClient client = new HttpClient();
            return client.PostAsync(_uri, con);
        }

        #endregion
    }
}
  

