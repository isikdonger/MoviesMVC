using Microsoft.AspNetCore.Http;
using System.Text.Json;

namespace CORE.Session.Services
{
    // Stores and retrieves objects in session as JSON strings. Session data is kept
    // in the memory of the server, separately for each browser.
    public class SessionService
    {
        // HttpContext can't be reached directly outside the controllers,
        // therefore IHttpContextAccessor is injected.
        private readonly IHttpContextAccessor _httpContextAccessor;

        public SessionService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        // Returns null if there is no data for the key.
        public T Get<T>(string key) where T : class
        {
            var value = _httpContextAccessor.HttpContext.Session.GetString(key);

            if (string.IsNullOrEmpty(value))
                return null;

            return JsonSerializer.Deserialize<T>(value);
        }

        // Does nothing if the instance is null.
        public void Set<T>(string key, T instance) where T : class
        {
            if (instance is not null)
            {
                var value = JsonSerializer.Serialize(instance);
                _httpContextAccessor.HttpContext.Session.SetString(key, value);
            }
        }

        public void Remove(string key)
        {
            _httpContextAccessor.HttpContext.Session.Remove(key);
        }
    }
}
