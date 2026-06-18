using Android.Content;
using LearnCrossPlatfrom.Services;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace LearnCrossPlatfrom.Android.Services
{
    internal class AndroidStorageService : IStorageService
    {
        public Task SaveAsync(string key, string value) => Task.CompletedTask;
        public Task<string?> LoadAsync(string key) => Task.FromResult<string?>(null);
        public Task DeleteAsync(string key) => Task.CompletedTask;
    }
}
