using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web.Script.Serialization;
using System.Windows;
using System.Windows.Media;
using ZenCommand.Models;

namespace ZenCommand.Services
{
    public class SettingsModel
    {
        public string ThemeKey { get; set; }
        public List<string> Favorites { get; set; }
        public List<string> Recent { get; set; }

        public SettingsModel()
        {
            ThemeKey = "cyber_green";
            Favorites = new List<string>();
            Recent = new List<string>();
        }
    }

    public class ThemeService
    {
        private readonly string _settingsPath;
        private readonly JavaScriptSerializer _serializer;

        public List<ThemeModel> AvailableThemes { get; private set; }
        public ThemeModel CurrentTheme { get; private set; }
        public SettingsModel Settings { get; private set; }

        public ThemeService()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string configDir = Path.Combine(baseDir, "config");
            _settingsPath = Path.Combine(configDir, "settings.json");
            _serializer = new JavaScriptSerializer();

            InitializeThemes();
            LoadSettings();
        }

        private void InitializeThemes()
        {
            AvailableThemes = new List<ThemeModel>
            {
                // 1. CYBER GREEN (Matrix Hacker Phosphor)
                new ThemeModel
                {
                    Key = "cyber_green",
                    DisplayName = "Matrix Hacker (Green)",
                    BgWindow = "#070B08",
                    BgPanel = "#0D1610",
                    BgCard = "#111E16",
                    BgInput = "#050A07",
                    BgTerminal = "#040705",
                    BorderPrimary = "#1C4D2E",
                    BorderAccent = "#00FF66",
                    TextPrimary = "#E8FAEE",
                    TextSecondary = "#4ADE80",
                    TextAccent = "#00FF66",
                    BtnBg = "#0E2416",
                    BtnFg = "#00FF66",
                    BtnBorder = "#00FF66",
                    BtnHoverBg = "#184227",
                    BtnAccentBg = "#00FF66",
                    BtnAccentFg = "#050A07"
                },

                // 2. AMBER CRT (Retro Terminal / Pip-Boy)
                new ThemeModel
                {
                    Key = "amber_crt",
                    DisplayName = "Amber CRT (Retro Gold)",
                    BgWindow = "#0C0904",
                    BgPanel = "#181207",
                    BgCard = "#20180A",
                    BgInput = "#0A0703",
                    BgTerminal = "#060401",
                    BorderPrimary = "#4D360E",
                    BorderAccent = "#FFB000",
                    TextPrimary = "#FFF7E6",
                    TextSecondary = "#FBBF24",
                    TextAccent = "#FFB000",
                    BtnBg = "#2B1E07",
                    BtnFg = "#FFB000",
                    BtnBorder = "#FFB000",
                    BtnHoverBg = "#47320D",
                    BtnAccentBg = "#FFB000",
                    BtnAccentFg = "#0C0904"
                },

                // 3. NORTON / BIOS BLUE (MS-DOS & BIOS)
                new ThemeModel
                {
                    Key = "bios_blue",
                    DisplayName = "Norton / BIOS (Cyan & Navy)",
                    BgWindow = "#04091A",
                    BgPanel = "#081333",
                    BgCard = "#0D1E4D",
                    BgInput = "#020511",
                    BgTerminal = "#020511",
                    BorderPrimary = "#1E3A8A",
                    BorderAccent = "#00FFFF",
                    TextPrimary = "#FFFFFF",
                    TextSecondary = "#38BDF8",
                    TextAccent = "#00FFFF",
                    BtnBg = "#0D2569",
                    BtnFg = "#00FFFF",
                    BtnBorder = "#00FFFF",
                    BtnHoverBg = "#153796",
                    BtnAccentBg = "#FFFF00",
                    BtnAccentFg = "#04091A"
                },

                // 4. RETRO 95 (Classic 90s Silver & Navy)
                new ThemeModel
                {
                    Key = "retro_95",
                    DisplayName = "Retro 95 (Classic Workstation)",
                    BgWindow = "#B0B0B0",
                    BgPanel = "#C6C6C6",
                    BgCard = "#D4D4D4",
                    BgInput = "#FFFFFF",
                    BgTerminal = "#000000",
                    BorderPrimary = "#808080",
                    BorderAccent = "#000080",
                    TextPrimary = "#000000",
                    TextSecondary = "#202020",
                    TextAccent = "#000080",
                    BtnBg = "#D4D4D4",
                    BtnFg = "#000000",
                    BtnBorder = "#404040",
                    BtnHoverBg = "#E8E8E8",
                    BtnAccentBg = "#000080",
                    BtnAccentFg = "#FFFFFF"
                },

                // 5. OBSIDIAN SYNTH (Cyberpunk Neon)
                new ThemeModel
                {
                    Key = "obsidian_synth",
                    DisplayName = "Obsidian Synth (Neon Purple)",
                    BgWindow = "#0B0714",
                    BgPanel = "#140D24",
                    BgCard = "#1D1333",
                    BgInput = "#07040C",
                    BgTerminal = "#06030A",
                    BorderPrimary = "#4A1D75",
                    BorderAccent = "#D946EF",
                    TextPrimary = "#FAF5FF",
                    TextSecondary = "#C084FC",
                    TextAccent = "#06B6D4",
                    BtnBg = "#261542",
                    BtnFg = "#F0ABFC",
                    BtnBorder = "#D946EF",
                    BtnHoverBg = "#3D216B",
                    BtnAccentBg = "#D946EF",
                    BtnAccentFg = "#0B0714"
                }
            };
        }

        public void LoadSettings()
        {
            Settings = new SettingsModel();
            try
            {
                if (File.Exists(_settingsPath))
                {
                    var loaded = _serializer.Deserialize<SettingsModel>(File.ReadAllText(_settingsPath));
                    if (loaded != null) Settings = loaded;
                }
            }
            catch (Exception ex) { AppInfo.Log("Could not read settings.json: " + ex.Message); }

            if (Settings.Favorites == null) Settings.Favorites = new List<string>();
            if (Settings.Recent == null) Settings.Recent = new List<string>();
            SelectTheme(Settings.ThemeKey);
        }

        public void SetTheme(string key)
        {
            SelectTheme(key);
            SaveSettings();
        }

        // Applies a theme without saving it.
        public void SelectTheme(string key)
        {
            CurrentTheme = AvailableThemes.FirstOrDefault(t => t.Key.Equals(key, StringComparison.OrdinalIgnoreCase)) ?? AvailableThemes[0];
            Settings.ThemeKey = CurrentTheme.Key;
            ApplyThemeToApplication(CurrentTheme);
        }

        public void SaveSettings()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(_settingsPath));
                File.WriteAllText(_settingsPath, _serializer.Serialize(Settings));
            }
            catch (Exception ex) { AppInfo.Log("Could not save settings.json: " + ex.Message); }
        }

        public void ApplyThemeToApplication(ThemeModel theme)
        {
            if (Application.Current == null) return;

            var res = Application.Current.Resources;
            res["DynBgWindow"] = theme.BrushBgWindow;
            res["DynBgPanel"] = theme.BrushBgPanel;
            res["DynBgCard"] = theme.BrushBgCard;
            res["DynBgInput"] = theme.BrushBgInput;
            res["DynBgTerminal"] = theme.BrushBgTerminal;

            res["DynBorderPrimary"] = theme.BrushBorderPrimary;
            res["DynBorderAccent"] = theme.BrushBorderAccent;

            res["DynTextPrimary"] = theme.BrushTextPrimary;
            res["DynTextSecondary"] = theme.BrushTextSecondary;
            res["DynTextAccent"] = theme.BrushTextAccent;
            // Retro 95 has a dark accent, which cannot be read on its black console.
            res["DynTextTerminal"] = theme.Key == "retro_95" ? Brushes.Gainsboro : theme.BrushTextAccent;

            res["DynBtnBg"] = theme.BrushBtnBg;
            res["DynBtnFg"] = theme.BrushBtnFg;
            res["DynBtnBorder"] = theme.BrushBtnBorder;
            res["DynBtnHoverBg"] = theme.BrushBtnHoverBg;

            res["DynBtnAccentBg"] = theme.BrushBtnAccentBg;
            res["DynBtnAccentFg"] = theme.BrushBtnAccentFg;
        }
    }
}
