using System;
using System.Linq;
using System.Management;
using System.IO.Ports;

namespace Deej.Services
{
    public class DeviceManager
    {
        private const string DEFAULT_VENDOR_ID = "VID_1A86";
        private const string DEFAULT_PRODUCT_ID = "PID_7523";

        public string DetectArduinoComPort()
        {
            // First try: Look for Arduino with specific VID/PID
            var comPort = FindComPortByVidPid(DEFAULT_VENDOR_ID, DEFAULT_PRODUCT_ID);
            
            if (!string.IsNullOrEmpty(comPort))
            {
                return comPort;
            }

            // Second try: Look for common Arduino VID/PIDs
            var arduinoVidPids = new[]
            {
                ("VID_2341", ""),      // Official Arduino
                ("VID_1A86", ""),      // CH340 (Chinese clones)
                ("VID_0403", ""),      // FTDI
                ("VID_10C4", ""),      // Silicon Labs CP210x
                ("VID_067B", ""),      // Prolific
            };

            foreach (var (vid, pid) in arduinoVidPids)
            {
                comPort = FindComPortByVidPid(vid, pid);
                if (!string.IsNullOrEmpty(comPort))
                {
                    return comPort;
                }
            }

            // Third try: Just get first available COM port
            var availablePorts = SerialPort.GetPortNames();
            if (availablePorts.Length > 0)
            {
                return availablePorts[0];
            }

            return null;
        }

        private string FindComPortByVidPid(string vendorId, string productId)
        {
            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_PnPEntity WHERE DeviceID LIKE '%USB%'"))
                {
                    foreach (ManagementObject device in searcher.Get())
                    {
                        var deviceId = device["DeviceID"]?.ToString();
                        var name = device["Name"]?.ToString();

                        if (string.IsNullOrEmpty(deviceId) || string.IsNullOrEmpty(name))
                            continue;

                        // Check if device matches VID
                        if (!deviceId.Contains(vendorId, StringComparison.OrdinalIgnoreCase))
                            continue;

                        // If PID is specified, check that too
                        if (!string.IsNullOrEmpty(productId) && 
                            !deviceId.Contains(productId, StringComparison.OrdinalIgnoreCase))
                            continue;

                        // Extract COM port from device name
                        var match = System.Text.RegularExpressions.Regex.Match(name, @"COM\d+");
                        if (match.Success)
                        {
                            return match.Value;
                        }
                    }
                }
            }
            catch (Exception)
            {
                // WMI query failed, fall back to other methods
            }

            return null;
        }

        public bool ResetDevice(string vendorId, string productId)
        {
            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_PnPEntity WHERE DeviceID LIKE '%USB%'"))
                {
                    foreach (ManagementObject device in searcher.Get())
                    {
                        var deviceId = device["DeviceID"]?.ToString();

                        if (string.IsNullOrEmpty(deviceId))
                            continue;

                        if (!deviceId.Contains(vendorId, StringComparison.OrdinalIgnoreCase))
                            continue;

                        if (!string.IsNullOrEmpty(productId) && 
                            !deviceId.Contains(productId, StringComparison.OrdinalIgnoreCase))
                            continue;

                        // Found the device - attempt reset
                        device.InvokeMethod("Disable", null);
                        System.Threading.Thread.Sleep(1000);
                        device.InvokeMethod("Enable", null);
                        System.Threading.Thread.Sleep(1000);
                        
                        return true;
                    }
                }
            }
            catch (Exception)
            {
                // Reset failed, but not critical
                return false;
            }

            return false;
        }

        public string[] GetAllComPorts()
        {
            return SerialPort.GetPortNames();
        }

        public bool IsComPortAvailable(string comPort)
        {
            return SerialPort.GetPortNames().Contains(comPort, StringComparer.OrdinalIgnoreCase);
        }
    }
}