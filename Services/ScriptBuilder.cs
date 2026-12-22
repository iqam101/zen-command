using System;
using System.Collections.Generic;
using System.Text;
using ZenCommand.Models;

namespace ZenCommand.Services
{
    /// <summary>Turns a command and the values the user typed into text that PowerShell can run.</summary>
    public static class ScriptBuilder
    {
        /// <summary>
        /// The script with its parameters set as variables. Values are single-quoted literals,
        /// so text typed by the user is never executed as code.
        /// </summary>
        public static string WithParameters(CommandItem command, IDictionary<string, string> values)
        {
            var sb = new StringBuilder();
            foreach (var p in command.Parameters)
            {
                string value;
                if (values == null || !values.TryGetValue(p.Name, out value)) value = p.Default;
                sb.Append('$').Append(p.Name).Append(" = ").Append(Literal(value)).Append("\r\n");
            }
            return sb.Append(command.Script).ToString();
        }

        public static string WithModuleCheck(CommandItem command, string script)
        {
            if (string.IsNullOrEmpty(command.Needs)) return script;
            string message = string.Format("This command needs the PowerShell module '{0}', which is not installed on this computer. {1}",
                command.Needs, InstallHint(command.Needs));
            return string.Format("if (-not (Get-Module -ListAvailable -Name {0})) {{ Write-Host {1}; return }}\r\n{2}",
                Literal(command.Needs), Literal(message), script);
        }

        public static string InstallHint(string module)
        {
            if (module.StartsWith("Microsoft.Graph") || module == "ExchangeOnlineManagement")
                return "Install it with: Install-Module " + module + " -Scope CurrentUser";
            if (module == "ActiveDirectory" || module == "GroupPolicy" || module == "DhcpServer" || module == "DnsServer" || module == "FailoverClusters" || module == "ServerManager")
                return "Run it on a server with that role, or add the RSAT tools under Settings > Optional features.";
            return "Run it on a computer that has this role or feature.";
        }

        // PowerShell also treats typographic single quotes as quote characters, so all of them are doubled.
        public static string Literal(string value)
        {
            var sb = new StringBuilder("'");
            foreach (char c in value ?? "")
            {
                if (c == '\'' || (c >= '\u2018' && c <= '\u201B')) sb.Append(c);
                sb.Append(c);
            }
            return sb.Append('\'').ToString();
        }

        /// <summary>Quotes one argument by the Windows command line rules, so quotes inside scripts survive.</summary>
        public static string QuoteArgument(string value)
        {
            var sb = new StringBuilder("\"");
            int slashes = 0;
            foreach (char c in value)
            {
                if (c == '\\') { slashes++; continue; }
                if (c == '"') sb.Append('\\', slashes * 2 + 1);
                else sb.Append('\\', slashes);
                slashes = 0;
                sb.Append(c);
            }
            return sb.Append('\\', slashes * 2).Append('"').ToString();
        }
    }
}
