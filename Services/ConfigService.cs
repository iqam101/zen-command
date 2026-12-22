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

        public bool SaveCustomButton(CommandItem item)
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
                File.WriteAllText(_configPath, _serializer.Serialize(list));
                // A copy in the scripts folder can also be run without Zen Command. The BOM keeps non-English text intact in PowerShell 5.
                bool batch = "Batch".Equals(item.Interpreter, StringComparison.OrdinalIgnoreCase);
                File.WriteAllText(GetScriptPath(item), item.Script, new System.Text.UTF8Encoding(!batch));
                return true;
            }
            catch (Exception ex)
            {
                AppInfo.Log("Could not save custom script: " + ex.Message);
                return false;
            }
        }

        private string GetScriptPath(CommandItem item)
        {
            string safeName = string.Join("_", item.Title.Split(Path.GetInvalidFileNameChars()));
            return Path.Combine(_scriptsDir, safeName + ("Batch".Equals(item.Interpreter, StringComparison.OrdinalIgnoreCase) ? ".bat" : ".ps1"));
        }

        /// <summary>The file in the scripts folder that belongs to a custom button or a discovered script.</summary>
        public string GetScriptFile(CommandItem item)
        {
            return string.IsNullOrEmpty(item.SourceFilePath) ? GetScriptPath(item) : item.SourceFilePath;
        }

        public void DeleteScript(CommandItem item)
        {
            var list = LoadCustomButtons();
            if (list.RemoveAll(c => c.Id == item.Id) > 0) File.WriteAllText(_configPath, _serializer.Serialize(list));
            string file = GetScriptFile(item);
            if (File.Exists(file)) File.Delete(file);
        }

        // The first line of a script may describe it: "# desc: ..." or "REM desc: ...".
        private static string GetSynopsis(string content)
        {
            var m = System.Text.RegularExpressions.Regex.Match(content, @"\A\uFEFF?(?:@echo off\s+)?(?:#|::|REM)\s*desc:\s*(.+)", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            return m.Success ? m.Groups[1].Value.Trim() : null;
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

                        // Whole words only: "dism" must not match "dismiss".
                        bool requiresAdmin = System.Text.RegularExpressions.Regex.IsMatch(scriptContent,
                            @"RunAsAdministrator|administrator privileges|\b(sfc|dism|gpupdate|Stop-Service|Start-Service|Restart-Service)\b",
                            System.Text.RegularExpressions.RegexOptions.IgnoreCase);

                        discovered.Add(new CommandItem
                        {
                            Id = "usb_" + fileName,
                            Title = title,
                            Category = "USB Custom Scripts",
                            Description = GetSynopsis(scriptContent) ?? "Script file from the scripts folder: " + Path.GetFileName(file),
                            Script = interpreter == "Batch" ? scriptContent : "& " + ScriptBuilder.Literal(file),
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
