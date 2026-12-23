using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Web.Script.Serialization;

namespace ZenCommand.Models
{
    public class CommandParameter
    {
        public string Name { get; set; }
        public string Label { get; set; }
        public string Default { get; set; }
        public bool Optional { get; set; }
        /// <summary>Name of the PickLists entry to choose from, or null when the value is typed.</summary>
        public string List { get; set; }
        /// <summary>Starts with the item in use now, for example the default printer.</summary>
        public bool PreferCurrent { get; set; }
    }

    public class CommandItem : INotifyPropertyChanged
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

        /// <summary>When and how to use the command.</summary>
        public string Usage { get; set; }
        /// <summary>"L1", "L2", "L3", or empty for custom scripts.</summary>
        public string Level { get; set; }
        /// <summary>"safe" (read-only), "change" or "danger".</summary>
        public string Risk { get; set; }
        /// <summary>PowerShell module that must be installed.</summary>
        public string Needs { get; set; }
        /// <summary>Needs keyboard input, so it always runs in its own window.</summary>
        public bool Interactive { get; set; }

        [ScriptIgnore]
        public List<CommandParameter> Parameters { get; set; }

        private bool _isFavorite;
        [ScriptIgnore]
        public bool IsFavorite
        {
            get { return _isFavorite; }
            set
            {
                _isFavorite = value;
                var handler = PropertyChanged;
                if (handler != null) handler(this, new PropertyChangedEventArgs("FavoriteGlyph"));
            }
        }

        [ScriptIgnore]
        public string FavoriteGlyph { get { return _isFavorite ? "★" : "☆"; } }
        [ScriptIgnore]
        public bool HasUsage { get { return !string.IsNullOrEmpty(Usage); } }
        [ScriptIgnore]
        public bool HasLevel { get { return !string.IsNullOrEmpty(Level); } }
        [ScriptIgnore]
        public string LevelLabel { get { return Level == "L3" ? "L3+" : Level; } }
        [ScriptIgnore]
        public bool IsChange { get { return Risk == "change"; } }
        [ScriptIgnore]
        public bool IsDanger { get { return Risk == "danger"; } }

        public event PropertyChangedEventHandler PropertyChanged;

        public CommandItem()
        {
            Id = Guid.NewGuid().ToString("N");
            Interpreter = "PowerShell";
            RequiresAdmin = false;
            Icon = "⚡";
            Category = "General";
            Tags = "";
            Level = "";
            Risk = "";
            Parameters = new List<CommandParameter>();
        }
    }
}
