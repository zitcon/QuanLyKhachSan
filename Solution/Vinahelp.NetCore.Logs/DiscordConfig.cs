using System;

namespace Vinahelp.NetCore.Logs
{
    public class DiscordConfig
    {
        public string AppName { get; set; }
        public string BotName { get; set; }

        public string ErrorWebhooksUrl { get; set; }

        public string WarningWebhooksUrl { get; set; }

        public string InformationWebhooksUrl { get; set; }

        

        public DiscordConfig()
        {
            BotName = "Vinahelp Bot";
            AppName = "Vinahelp App";
            ErrorWebhooksUrl = String.Empty;
            WarningWebhooksUrl = String.Empty; ;
            InformationWebhooksUrl = String.Empty;
        }
    }

}

