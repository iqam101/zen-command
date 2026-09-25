namespace ZenCommand.Models
{
    public class DriveInfoItem
    {
        public string Name { get; set; }
        public string VolumeLabel { get; set; }
        public string DriveType { get; set; }
        public double TotalSizeGB { get; set; }
        public double FreeSpaceGB { get; set; }
        public double UsedSpaceGB { get; set; }
        public int UsedPercent { get; set; }
        public int FreePercent { get; set; }
        public string StatusColor { get; set; } // Hex or named brush
        public bool IsSystem { get; set; }
        public bool IsUsb { get; set; }

        public string DisplayText
        {
            get
            {
                return string.Format("{0} [{1}] - {2:F1} GB free of {3:F1} GB ({4}% used)",
                    Name, string.IsNullOrEmpty(VolumeLabel) ? "Drive" : VolumeLabel, FreeSpaceGB, TotalSizeGB, UsedPercent);
            }
        }
    }
}
