using Microsoft.Extensions.Caching.Memory;
using Vinahelp.NetCore.Logs;

namespace Vinahelp.Common.Caches
{
    public class CacheObject
    {
        #region Fields

        private const int TimeLiveCache = 3600; //Second
        private MemoryCache _cache;

        #endregion


        #region Properties

        private WriteLog Log { get; set; }

        #endregion


        #region Contructors

        public CacheObject(MemoryCache memory, WriteLog log)
        {
            _cache = memory;
            Log = log;
        }


        #endregion


        #region Public Methods

        public void SetObjectAbsoluteCache<T>(string key, T data, int milliseconds) where T : class
        {
            MemoryCacheEntryOptions options = new MemoryCacheEntryOptions()
                .SetSize(1)
                .SetPriority(CacheItemPriority.Normal)
                .SetAbsoluteExpiration(TimeSpan.FromMilliseconds(milliseconds));
            _cache.Set(key, data, options);
        }

        public void SetObjectSlidingCache<T>(string key, T data, int milliseconds) where T : class
        {
            MemoryCacheEntryOptions options = new MemoryCacheEntryOptions()
                .SetSize(1)
                .SetPriority(CacheItemPriority.Normal)
                .SetSlidingExpiration(TimeSpan.FromMilliseconds(milliseconds));
            _cache.Set(key, data, options);
        }

        public T GetObjectCache<T>(string key) where T : class
        {
            return _cache.Get<T>(key);
        }


        public T GetFromCache<T>(Func<T> func, int seconds, string name, params object[] itemNameParts) where T : class
        {
            string key = GetKey(name, itemNameParts);
            DataCache dataCache = GetCache(key);

            if (dataCache == null || dataCache.Data == null)
            {
                dataCache = SetCache(key, func, seconds);
            }
            else
            {
                //Nếu hết hạn recache thì recache lại
                if (dataCache.ExpirateTime <= DateTime.Now)
                {
                    Task.Factory.StartNew(() =>
                    {
                        SetCache(key, func, seconds);
                    }).ContinueWith((t) => t.Dispose());
                }
            }
            if(dataCache != null)
            {
                return (T)dataCache.Data;
            }
            return null;
        }

        public void ClearCache(string name, params object[] itemNameParts)
        {
            string key = GetKey(name, itemNameParts);
            _cache.Remove(key);
        }

        #endregion


        #region Helper Methods

        private string GetKey(string name, params object[] parts)
        {
            return String.Format("{0}|{1}", name, String.Join("|", parts));
        }

        private DataCache GetCache(string key)
        {
            DataCache dataCache = _cache.Get<DataCache>(key);
            return dataCache;
        }

        private DataCache SetCache(string key, Func<object> func, int seconds)
        {
            DataCache dataCache = new DataCache(func, seconds, Log);
            MemoryCacheEntryOptions options = new MemoryCacheEntryOptions().SetSlidingExpiration(TimeSpan.FromSeconds(TimeLiveCache + seconds));
            _cache.Set(key, dataCache, options);

            return dataCache;
        }

        #endregion
    }
}

