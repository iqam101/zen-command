using System;

namespace ZenCommand.Models
{
    public class CommandItem
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }
        public string Script { get; set; }
        public string Interpreter { get; set; } // "PowerShell" or "Batch"
        public bool RequiresAdmin { get; set; }
        public string Icon { get; set; }
        public bool IsCustom { get; set; }
        public string SourceFilePath { get; set; }
        public string Tags { get; set; }

        public CommandItem()
        {
            Id = Guid.NewGuid().ToString("N");
            Interpreter = "PowerShell";
            RequiresAdmin = false;
            Icon = "⚡";
            Category = "General";
            Tags = "";
        }
    }
}
