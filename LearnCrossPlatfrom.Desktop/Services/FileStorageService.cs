using LearnCrossPlatfrom.Services;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace LearnCrossPlatfrom.Desktop.Services
{
    internal class FileStorageService : IStorageService
    {
        private readonly string _folder =
        Path.Combine(Environment.GetFolderPath(
            Environment.SpecialFolder.ApplicationData), "MyApp");

        public async Task SaveAsync(string key, string value)
        {
            Directory.CreateDirectory(_folder);
            await File.WriteAllTextAsync(Path.Combine(_folder, key), value);
        }

        public async Task<string?> LoadAsync(string key)
        {
            var path = Path.Combine(_folder, key);
            return File.Exists(path) ? await File.ReadAllTextAsync(path) : null;
        }

        public Task DeleteAsync(string key)
        {
            var path = Path.Combine(_folder, key);
            if (File.Exists(path)) File.Delete(path);
            return Task.CompletedTask;
        }
    }
}
