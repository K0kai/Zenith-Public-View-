using System.Diagnostics;
using System.Runtime.Caching;

namespace ArcherTools_0._0._1.ocr
{
    public static class OcrRectCache
    {
        private static readonly MemoryCache Cache = new MemoryCache("OcrRectCache");
        private static readonly CacheItemPolicy CachePolicy = new CacheItemPolicy
        {
            AbsoluteExpiration = DateTimeOffset.Now.AddMinutes(10) // Set cache expiration time
        };

        /// <summary>
        /// Adds a rectangle to the cache with the specified key.
        /// </summary>
        /// <param name="key"></param>
        /// <param name="rectangle"></param>
        /// <exception cref="ArgumentNullException"></exception>
        public static void Store(string key, Rectangle rectangle)
        {
            if (rectangle.IsEmpty) throw new ArgumentNullException(nameof(rectangle));
            Debug.WriteLine($"Storing rectangle for key: {key} - {rectangle}");
            Cache.Set(key, rectangle, CachePolicy);
        }
        /// <summary>
        /// Retrieves a rectangle from the cache using the specified key.
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public static Rectangle? Retrieve(string key)
        {
            Debug.WriteLine(Cache.Contains(key) ? $"Cache hit for key: {key}" : $"Cache miss for key: {key}");
            if (Cache.Get(key) is Rectangle cachedRect)
            {
                Debug.WriteLine($"Retrieved rectangle for key: {key} - {cachedRect}");
                return cachedRect;
            }
            return null;
        }
        /// <summary>
        /// Removes a rectangle from the cache using the specified key.
        /// </summary>
        /// <param name="key"></param>
        public static void Clear(string key)
        {
            Cache.Remove(key);
        }
        /// <summary>
        /// Clears all items from the cache.
        /// </summary>
        /// <remarks>This method iterates through the cache and removes all entries.  Use this method to
        /// completely reset the cache to an empty state.</remarks>
        public static void ClearAll()
        {
            foreach (var item in Cache)
            {
                Cache.Remove(item.Key);
            }
        }
    }


}
