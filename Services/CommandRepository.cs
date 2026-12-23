using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using ZenCommand.Models;

namespace ZenCommand.Services
{
    /// <summary>Loads the built-in commands from the embedded Catalog/*.zcmd files.</summary>
    public static class CommandRepository
    {
        // Everyday troubleshooting first, plain shortcuts last.
        private static readonly string[] CategoryOrder =
        {
            "System & Diagnostics", "Performance", "Network & Connectivity", "Storage & Disks", "Printers & Devices",
            "Users & Accounts", "Active Directory", "Windows Server & AD", "Virtualization & Cluster", "Security & Defender",
            "Updates & Patching", "Microsoft 365 & Office", "Remote Support", "Repair & Maintenance",
            "Automation & PowerShell", "App Installers", "Windows Tools & Settings"
        };

        public static List<CommandItem> GetPredefinedCommands()
        {
            var result = new List<CommandItem>();
            var assembly = Assembly.GetExecutingAssembly();
            foreach (string name in assembly.GetManifestResourceNames().Where(n => n.EndsWith(".zcmd")).OrderBy(n => n))
            {
                using (var reader = new StreamReader(assembly.GetManifestResourceStream(name), Encoding.UTF8))
                {
                    result.AddRange(Parse(reader.ReadToEnd(), name));
                }
            }
            return result.OrderBy(c => c.Level).ThenBy(c => Array.IndexOf(CategoryOrder, c.Category))
                .ThenBy(c => c.Id == "l1_quick_triage" ? 0 : 1).ThenBy(c => c.Title).ToList();
        }

        public static List<CommandItem> Parse(string text, string source)
        {
            var items = new List<CommandItem>();
            CommandItem item = null;
            StringBuilder script = null;
            int lineNumber = 0;

            foreach (string line in text.Replace("\r", "").Split('\n'))
            {
                lineNumber++;
                if (line.StartsWith("@@ "))
                {
                    Finish(item, script);
                    item = new CommandItem { Id = line.Substring(3).Trim(), Risk = "safe" };
                    script = null;
                    items.Add(item);
                }
                else if (script != null)
                {
                    script.Append(line).Append("\r\n");
                }
                else if (item != null && line.Trim().Length > 0 && !line.StartsWith("#"))
                {
                    int colon = line.IndexOf(':');
                    if (colon < 0) throw new FormatException(string.Format("{0} line {1}: expected 'key: value'.", source, lineNumber));
                    string value = line.Substring(colon + 1).Trim();
                    switch (line.Substring(0, colon))
                    {
                        case "title": item.Title = value; break;
                        case "cat": item.Category = value; break;
                        case "lvl": item.Level = value; break;
                        case "risk": item.Risk = value; break;
                        case "admin": item.RequiresAdmin = value == "yes"; break;
                        case "mode": item.Interactive = value == "terminal"; break;
                        case "needs": item.Needs = value; break;
                        case "icon": item.Icon = value; break;
                        case "desc": item.Description = value; break;
                        case "use": item.Usage = value; break;
                        case "tags": item.Tags = value; break;
                        case "param": item.Parameters.Add(ParseParameter(value)); break;
                        case "script": script = new StringBuilder(); break;
                        default: throw new FormatException(string.Format("{0} line {1}: unknown key.", source, lineNumber));
                    }
                }
            }
            Finish(item, script);
            return items;
        }

        // Name | Label | Default | options (optional, current, list=...)
        private static CommandParameter ParseParameter(string value)
        {
            string[] p = value.Split('|').Select(x => x.Trim()).ToArray();
            string[] options = p.Length > 3 ? p[3].Split(',').Select(x => x.Trim()).ToArray() : new string[0];
            string list = options.FirstOrDefault(o => o.StartsWith("list="));
            return new CommandParameter
            {
                Name = p[0],
                Label = p.Length > 1 ? p[1] : p[0],
                Default = p.Length > 2 ? Environment.ExpandEnvironmentVariables(p[2]) : "",
                Optional = options.Contains("optional"),
                PreferCurrent = options.Contains("current"),
                List = list == null ? null : list.Substring(5)
            };
        }

        private static void Finish(CommandItem item, StringBuilder script)
        {
            if (item != null) item.Script = script == null ? "" : script.ToString().Trim();
        }
    }
}
