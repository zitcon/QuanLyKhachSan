using Newtonsoft.Json;

namespace Vinahelp.Common.Shared.Contracts.Requests
{
    public class TrackUserInfoRequest
    {
        #region Public Properties

        public long UserId { get; set; }


        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string IpAddress { get; set; }


        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string DeviceName { get; set; }


        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Agent { get; set; }


        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string PageUrl { get; set; }


        #endregion


        #region Constructor

        public TrackUserInfoRequest()
        {

        }

        #endregion
    }
}

