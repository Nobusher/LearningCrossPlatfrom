using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace LearnCrossPlatfrom.Services
{
    public interface IStorageService
    {
        Task SaveAsync(string key, string value);
        Task<string?> LoadAsync(string key);
        Task DeleteAsync(string key);
    }
}
