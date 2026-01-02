using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Management;
using System.Net.NetworkInformation;
using System.Management.Instrumentation;
using System.Windows.Forms;
using System.Management;

namespace TextSize
{
    public class SystemInfo
    {
        public static string GetDeviceName() => Environment.MachineName;

        private static string GetMacAddress()
        {
            try
            {
                foreach (NetworkInterface ni in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if (ni.OperationalStatus == OperationalStatus.Up)
                    {
                        return BitConverter.ToString(ni.GetPhysicalAddress().GetAddressBytes()).Replace("-", ":");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error fetching MAC address: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return string.Empty;
        }

        public static string GetProcessorId()
        {
            string processorId = string.Empty;

            // Use the correct ManagementObjectSearcher instead of ManagementConfigurationType
            ManagementObjectSearcher searcher = new ManagementObjectSearcher("select ProcessorId from Win32_Processor");
            // Iterate through the results and get the processor ID
            foreach (ManagementObject obj in searcher.Get())
            {
                processorId = obj["ProcessorId"].ToString();
            }

            return processorId;
        }

    }
}
