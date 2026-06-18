using System;
using System.Collections.Generic;
using System.Text;

namespace LearnCrossPlatfrom.Models
{
    public class Note
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Title { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;

        public string Serialize() => $"{Id}|{Title.Replace("|", "﹒")}|{Text.Replace("|", "﹒")}";

        public static Note Deserialize(string raw)
        {
            var parts = raw.Split('|');
            return new Note
            {
                Id = parts[0],
                Title = parts[1].Replace("﹒", "|"),
                Text = parts[2].Replace("﹒", "|")
            };
        }
    }
}
