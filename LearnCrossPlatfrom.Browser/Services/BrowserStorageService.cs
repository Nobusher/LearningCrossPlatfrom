using LearnCrossPlatfrom.Services;
using System.Threading.Tasks;

namespace LearnCrossPlatfrom.Browser.Services
{
    public class BrowserStorageService : IStorageService
    {
        public async Task SaveAsync(string key, string value)
        {
            BrowserStorage.SetItem(key, value);
            BrowserStorage.ConsoleLog($"Saved: {key} = {value}");
        }

        public async Task<string?> LoadAsync(string key)
        {
            return BrowserStorage.GetItem(key);
        }

        public Task DeleteAsync(string key)
        {
            BrowserStorage.RemoveItem(key);
            return Task.CompletedTask;
        }
    }
}
