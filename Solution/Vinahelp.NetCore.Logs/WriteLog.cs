using System;
using System.Threading.Tasks;

namespace Vinahelp.NetCore.Logs
{
    public class WriteLog
    {
        #region Fields

        private readonly LogCoreConfig _logConfig;

        private DiscordClient _discordClient;

        #endregion


        #region Constructors

        public WriteLog(LogCoreConfig logConfig)
        {
            _logConfig = logConfig;

            if (logConfig.UseDiscord)
            {
                _discordClient = new DiscordClient();
            }
        }

        #endregion


        #region Public Methods

        public void Error(string message, LogType type)
        {
            Error(message, null, type);
        }

        public void Error(string message, Exception ex)
        {
            Error(message, ex, LogType.ERROR);
        }

        public void Error(string message)
        {
            Error(message, null, LogType.ERROR);
        }

        public void Error(string message, Exception ex, LogType type)
        {
            if (_logConfig.UseSlack)
            {
                Task.Run(() => SlackLogError(message, ex, type));
            }

            if (_logConfig.UseDiscord)
            {
                DiscordLogError(message, ex, type);
            }
        }

        #endregion


        #region Helper Methods


        private void SlackLogError(string message, Exception ex = null, LogType type = LogType.ERROR)
        {
            if (type == LogType.INFORMATION && !_logConfig.SlackLog.Infomation)
            {
                return;
            }
            if (type == LogType.WARNING && !_logConfig.SlackLog.Warnning)
            {
                return;
            }

            if (ex != null)
            {
                message = String.Format("{0}", message);
                while (ex != null)
                {
                    message = String.Format("{1}{0}{2}{0}{3}{0}", Environment.NewLine, message, ex.Message, ex.StackTrace);
                    ex = ex.InnerException;
                }
                //ex.InnerException
            }
            else
            {
                message = String.Format("{0}", message);
            }

            message = String.Format("{1}{0}{2}", Environment.NewLine, type, message);

            try
            {
                string webHooksUrl = _logConfig.SlackLog.SlackWebhooksUrl;
                string username = _logConfig.SlackLog.SlackUserName;

                string channelName = _logConfig.SlackLog.InformationChannel;
                if (type == LogType.WARNING && !String.IsNullOrEmpty(_logConfig.SlackLog.WarningChannel))
                {
                    channelName = _logConfig.SlackLog.WarningChannel;
                }
                else if (type == LogType.ERROR && !String.IsNullOrEmpty(_logConfig.SlackLog.ErrorChannel))
                {
                    channelName = _logConfig.SlackLog.ErrorChannel;
                }                

                var slack = new SlackClient(webHooksUrl);
                slack.PostMessage(username: username,
                                  text: message,
                                  channel: channelName);
            }
            catch (Exception e)
            {
                //Todo Nothing
            }
        }


        private Task DiscordLogError(string message, Exception ex = null, LogType type = LogType.ERROR)
        {
            if (_logConfig.DiscordLog == null) 
            {
                return Task.CompletedTask;
            }

            try
            {
                string webhooksUrl = _logConfig.DiscordLog.ErrorWebhooksUrl;
                string appName = _logConfig.DiscordLog.AppName;
                string botName = _logConfig.DiscordLog.BotName;
                string collorStr = "";

                if (type == LogType.ERROR)
                {
                    collorStr = "FF0000";
                }
                else if (type == LogType.WARNING)
                {
                    collorStr = "f47d1d";
                }
                else if (type == LogType.INFORMATION)
                {
                    collorStr = "86aef8";
                }

                if (type == LogType.WARNING && !String.IsNullOrEmpty(_logConfig.DiscordLog.WarningWebhooksUrl))
                {
                    webhooksUrl = _logConfig.DiscordLog.WarningWebhooksUrl;
                }
                else if (type == LogType.INFORMATION && !String.IsNullOrEmpty(_logConfig.DiscordLog.InformationWebhooksUrl))
                {
                    webhooksUrl = _logConfig.DiscordLog.InformationWebhooksUrl;
                }

                if (ex != null)
                {
                    message = String.Format("{0}", message);
                    while (ex != null)
                    {
                        message = String.Format("{1}{0}{2}{0}{3}{0}", Environment.NewLine, message, ex.Message, ex.StackTrace);
                        ex = ex.InnerException;
                    }
                }
                else
                {
                    message = String.Format("{0}", message);
                }

                return _discordClient.PostMessage(webhooksUrl, botName, appName, message, collorStr);
            }
            catch (Exception e)
            {
                //Todo Nothing
            } 
            return Task.CompletedTask;
        }

        #endregion
    }
}

