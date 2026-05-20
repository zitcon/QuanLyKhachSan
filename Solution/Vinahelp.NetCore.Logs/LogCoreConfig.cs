using Newtonsoft.Json;
using System;

namespace Vinahelp.NetCore.Logs
{
    public class LogCoreConfig
    {
        public bool UseMail { get; set; }

        public bool UseSlack { get; set; }

        public bool UseDiscord { get; set; }


        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public Mail MailLog { get; set; }

        public Slack SlackLog { get; set; }


        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public DiscordConfig DiscordLog { get; set; }

        public LogCoreConfig()
        {
            UseMail = false;
            UseSlack = true;
            UseDiscord = false;
            MailLog = new Mail();
            SlackLog = new Slack();
            DiscordLog = new DiscordConfig();
        }
    }

    public class Mail
    {
        public bool Infomation { get; set; }

        public bool Warnning { get; set; }

        public bool Error { get; set; }

        public Mail()
        {
            Infomation = true;
            Warnning = true;
            Error = true;
        }
    }


    public class Slack
    {
        public string SlackWebhooksUrl { get; set; }

        public string SlackUserName { get; set; }

        public string InformationChannel { get; set; }

        public string ErrorChannel { get; set; }

        public string WarningChannel { get; set; }

        public bool Infomation { get; set; }

        public bool Warnning { get; set; }

        public bool Error { get; set; }

        public Slack()
        {
            SlackWebhooksUrl = String.Empty;
            SlackUserName = String.Empty;;
            InformationChannel = String.Empty;
            ErrorChannel = String.Empty;
            WarningChannel = String.Empty;

            Infomation = true;
            Warnning = true;
            Error = true;
        }
    }
}

