using System.Windows.Media;

namespace ZenCommand.Models
{
    public class ThemeModel
    {
        public string Key { get; set; }
        public string DisplayName { get; set; }
        
        public string BgWindow { get; set; }
        public string BgPanel { get; set; }
        public string BgCard { get; set; }
        public string BgInput { get; set; }
        public string BgTerminal { get; set; }
        
        public string BorderPrimary { get; set; }
        public string BorderAccent { get; set; }
        
        public string TextPrimary { get; set; }
        public string TextSecondary { get; set; }
        public string TextAccent { get; set; }
        
        public string BtnBg { get; set; }
        public string BtnFg { get; set; }
        public string BtnBorder { get; set; }
        public string BtnHoverBg { get; set; }
        public string BtnAccentBg { get; set; }
        public string BtnAccentFg { get; set; }

        public Brush BrushBgWindow
        {
            get { return (Brush)new BrushConverter().ConvertFromString(BgWindow); }
        }
        public Brush BrushBgPanel
        {
            get { return (Brush)new BrushConverter().ConvertFromString(BgPanel); }
        }
        public Brush BrushBgCard
        {
            get { return (Brush)new BrushConverter().ConvertFromString(BgCard); }
        }
        public Brush BrushBgInput
        {
            get { return (Brush)new BrushConverter().ConvertFromString(BgInput); }
        }
        public Brush BrushBgTerminal
        {
            get { return (Brush)new BrushConverter().ConvertFromString(BgTerminal); }
        }
        
        public Brush BrushBorderPrimary
        {
            get { return (Brush)new BrushConverter().ConvertFromString(BorderPrimary); }
        }
        public Brush BrushBorderAccent
        {
            get { return (Brush)new BrushConverter().ConvertFromString(BorderAccent); }
        }
        
        public Brush BrushTextPrimary
        {
            get { return (Brush)new BrushConverter().ConvertFromString(TextPrimary); }
        }
        public Brush BrushTextSecondary
        {
            get { return (Brush)new BrushConverter().ConvertFromString(TextSecondary); }
        }
        public Brush BrushTextAccent
        {
            get { return (Brush)new BrushConverter().ConvertFromString(TextAccent); }
        }

        public Brush BrushBtnBg
        {
            get { return (Brush)new BrushConverter().ConvertFromString(BtnBg); }
        }
        public Brush BrushBtnFg
        {
            get { return (Brush)new BrushConverter().ConvertFromString(BtnFg); }
        }
        public Brush BrushBtnBorder
        {
            get { return (Brush)new BrushConverter().ConvertFromString(BtnBorder); }
        }
        public Brush BrushBtnHoverBg
        {
            get { return (Brush)new BrushConverter().ConvertFromString(BtnHoverBg); }
        }
        public Brush BrushBtnAccentBg
        {
            get { return (Brush)new BrushConverter().ConvertFromString(BtnAccentBg); }
        }
        public Brush BrushBtnAccentFg
        {
            get { return (Brush)new BrushConverter().ConvertFromString(BtnAccentFg); }
        }
    }
}
