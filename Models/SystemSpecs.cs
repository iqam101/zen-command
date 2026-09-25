using System.Collections.Generic;

namespace ZenCommand.Models
{
    public class SystemSpecs
    {
        public string ComputerName { get; set; }
        public string DomainOrWorkgroup { get; set; }
        public string UserName { get; set; }
        public bool IsAdmin { get; set; }
        public string AdminStatusText
        {
            get { return IsAdmin ? "[ADMIN ELEVATED]" : "[STANDARD USER]"; }
        }
        public string AdminBadgeColor
        {
            get { return IsAdmin ? "#00FF66" : "#FFB000"; }
        }
        
        public string OsName { get; set; }
        public string OsBuild { get; set; }
        public string LastBootTime { get; set; }
        public string UptimeFormatted { get; set; }
        
        public string CpuName { get; set; }
        public double TotalRamGB { get; set; }
        public double UsedRamGB { get; set; }
        public int RamUsagePercent { get; set; }
        
        public string IpAddress { get; set; }
        public string Gateway { get; set; }
        public string DnsServers { get; set; }
        public string MacAddress { get; set; }
        public string ActiveAdapterName { get; set; }
        
        public List<DriveInfoItem> Drives { get; set; }

        public SystemSpecs()
        {
            ComputerName = "DETECTING...";
            DomainOrWorkgroup = "...";
            UserName = "...";
            OsName = "Windows";
            OsBuild = "...";
            LastBootTime = "...";
            UptimeFormatted = "...";
            CpuName = "CPU";
            IpAddress = "0.0.0.0";
            Gateway = "0.0.0.0";
            DnsServers = "...";
            MacAddress = "00:00:00:00:00:00";
            ActiveAdapterName = "...";
            Drives = new List<DriveInfoItem>();
        }
    }
}
