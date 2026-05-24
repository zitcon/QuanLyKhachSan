using System;
using Vinahelp.NetCore.Logs;

namespace Vinahelp.Common.Caches
{
    public class DataCache
    {
        #region Properties

        public object Data { get; set; }

        public DateTime ExpirateTime { get; set; }

        public Func<object> Func { get; set; }

        private WriteLog Log { get; set; }

        #endregion


        #region Constructors

        public DataCache(Func<object> func, int seconds, WriteLog log)
        {
            Log = log;
            Func = func;
            ExpirateTime = DateTime.Now.AddSeconds(seconds); 
            try
            {
                var data = func.Invoke();
                if (data != null)
                {
                    Data = data;
                }
            }
            catch (Exception ex)
            {
                Log.Error("Lỗi Invoke từ DataCache", ex, LogType.ERROR);
            }
        }

        #endregion


        #region Public Methods

        public void ResetData(int? seconds = null)
        {
            try
            {
                var data = Func.Invoke();
                if (data != null)
                {
                    Data = data;
                    if (seconds.HasValue)
                    {
                        ExpirateTime = DateTime.Now.AddSeconds(seconds.Value);
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error("Lỗi Invoke từ DataCache", ex, LogType.ERROR);
            }
        }

        #endregion
    }
}

