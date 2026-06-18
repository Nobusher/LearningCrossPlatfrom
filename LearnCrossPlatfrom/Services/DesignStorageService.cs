using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace LearnCrossPlatfrom.Services
{
    public class DesignStorageService : IStorageService
    {
        public Task SaveAsync(string key, string value) => Task.CompletedTask;
        public Task<string?> LoadAsync(string key) => Task.FromResult<string?>(null);
        public Task DeleteAsync(string key) => Task.CompletedTask;
    }
}
