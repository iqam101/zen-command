using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Script.Serialization;
using ZenCommand.Models;

namespace ZenCommand.Services
{
    public class ConfigService
    {
        private readonly string _configPath;
        private readonly string _scriptsDir;
        private readonly JavaScriptSerializer _serializer;

        public ConfigService()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string configDir = Path.Combine(baseDir, "config");
            _scriptsDir = Path.Combine(baseDir, "scripts");
            _configPath = Path.Combine(configDir, "custom_buttons.json");

            if (!Directory.Exists(configDir))
            {
                try { Directory.CreateDirectory(configDir); } catch { }
            }
            if (!Directory.Exists(_scriptsDir))
            {
                try { Directory.CreateDirectory(_scriptsDir); } catch { }
            }

            _serializer = new JavaScriptSerializer();
        }

        public List<CommandItem> LoadCustomButtons()
        {
            var list = new List<CommandItem>();
            try
            {
                if (File.Exists(_configPath))
                {
                    string json = File.ReadAllText(_configPath);
                    var items = _serializer.Deserialize<List<CommandItem>>(json);
                    if (items != null)
                    {
                        foreach (var item in items)
                        {
                            item.IsCustom = true;
                            list.Add(item);
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Fallback to empty if file corrupted
            }

            return list;
        }

        public void SaveCustomButton(CommandItem item)
        {
            var list = LoadCustomButtons();
            // Check if already exists
            int existingIndex = list.FindIndex(c => c.Id == item.Id || c.Title.Equals(item.Title, StringComparison.OrdinalIgnoreCase));
            if (existingIndex >= 0)
            {
                list[existingIndex] = item;
            }
            else
            {
                list.Add(item);
            }

            try
            {
                string json = _serializer.Serialize(list);
                File.WriteAllText(_configPath, json);

                // Also save script as .ps1 or .bat in scripts folder if requested
                string safeName = string.Join("_", item.Title.Split(Path.GetInvalidFileNameChars()));
                string ext = item.Interpreter.Equals("Batch", StringComparison.OrdinalIgnoreCase) ? ".bat" : ".ps1";
                string scriptFilePath = Path.Combine(_scriptsDir, safeName + ext);
                File.WriteAllText(scriptFilePath, item.Script);
                item.SourceFilePath = scriptFilePath;
            }
            catch { }
        }

        public void DeleteCustomButton(string id)
        {
            var list = LoadCustomButtons();
            list.RemoveAll(c => c.Id == id);
            try
            {
                string json = _serializer.Serialize(list);
                File.WriteAllText(_configPath, json);
            }
            catch { }
        }

        public List<CommandItem> DiscoverUsbScripts()
        {
            var discovered = new List<CommandItem>();
            try
            {
                if (Directory.Exists(_scriptsDir))
                {
                    var files = Directory.GetFiles(_scriptsDir, "*.*")
                        .Where(f => f.EndsWith(".ps1", StringComparison.OrdinalIgnoreCase) || 
                                    f.EndsWith(".bat", StringComparison.OrdinalIgnoreCase) ||
                                    f.EndsWith(".cmd", StringComparison.OrdinalIgnoreCase));

                    foreach (var file in files)
                    {
                        string fileName = Path.GetFileNameWithoutExtension(file);
                        string ext = Path.GetExtension(file).ToLower();
                        string title = fileName.Replace("_", " ").Replace("-", " ");
                        string interpreter = (ext == ".bat" || ext == ".cmd") ? "Batch" : "PowerShell";

                        string scriptContent = "";
                        try { scriptContent = File.ReadAllText(file); } catch { }

                        bool requiresAdmin = scriptContent.IndexOf("Admin", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                              scriptContent.IndexOf("sfc", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                              scriptContent.IndexOf("dism", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                              scriptContent.IndexOf("gpupdate", StringComparison.OrdinalIgnoreCase) >= 0;

                        discovered.Add(new CommandItem
                        {
                            Id = "usb_" + fileName,
                            Title = title,
                            Category = "USB Custom Scripts",
                            Description = string.Format("Direct script from USB: scripts\\{0}", Path.GetFileName(file)),
                            Script = string.Format("& '{0}'", file.Replace("'", "''")),
                            Interpreter = interpreter,
                            RequiresAdmin = requiresAdmin,
                            Icon = "📁",
                            IsCustom = true,
                            SourceFilePath = file,
                            Tags = "usb, script, " + fileName
                        });
                    }
                }
            }
            catch { }

            return discovered;
        }
    }
}
