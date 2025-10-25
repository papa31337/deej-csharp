using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using NAudio.CoreAudioApi;

namespace Deej.Services
{
    public class AudioService
    {
        private MMDeviceEnumerator deviceEnumerator;
        private MMDevice defaultDevice;
        private Dictionary<int, AudioSessionControl> sessionCache;

        public AudioService()
        {
            deviceEnumerator = new MMDeviceEnumerator();
            defaultDevice = deviceEnumerator.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);
            sessionCache = new Dictionary<int, AudioSessionControl>();
        }

        public void SetVolume(string target, float volume)
        {
            target = target.ToLower();

            // Special targets
            if (target == "master")
            {
                SetMasterVolume(volume);
            }
            else if (target == "mic")
            {
                SetMicrophoneVolume(volume);
            }
            else if (target == "system")
            {
                SetSystemSoundsVolume(volume);
            }
            else if (target == "deej.current")
            {
                SetCurrentAppVolume(volume);
            }
            else if (target == "deej.unmapped")
            {
                SetUnmappedAppsVolume(volume);
            }
            else if (target.Contains("(")) // Device name
            {
                SetDeviceVolume(target, volume);
            }
            else // Process name
            {
                SetProcessVolume(target, volume);
            }
        }

        private void SetMasterVolume(float volume)
        {
            defaultDevice.AudioEndpointVolume.MasterVolumeLevelScalar = volume;
        }

        private void SetMicrophoneVolume(float volume)
        {
            var micDevice = deviceEnumerator.GetDefaultAudioEndpoint(DataFlow.Capture, Role.Communications);
            micDevice.AudioEndpointVolume.MasterVolumeLevelScalar = volume;
        }

        private void SetSystemSoundsVolume(float volume)
        {
            var sessionManager = defaultDevice.AudioSessionManager;
            var sessions = sessionManager.Sessions;

            for (int i = 0; i < sessions.Count; i++)
            {
                var session = sessions[i];
                if (session.IsSystemSoundsSession)
                {
                    session.SimpleAudioVolume.Volume = volume;
                    break;
                }
            }
        }

        private void SetProcessVolume(string processName, float volume)
        {
            processName = processName.ToLower();
            var sessionManager = defaultDevice.AudioSessionManager;
            var sessions = sessionManager.Sessions;

            for (int i = 0; i < sessions.Count; i++)
            {
                var session = sessions[i];
                var processId = (int)session.GetProcessID;

                if (processId == 0) continue;

                try
                {
                    var process = Process.GetProcessById(processId);
                    if (process.ProcessName.ToLower() + ".exe" == processName ||
                        process.ProcessName.ToLower() == processName.Replace(".exe", ""))
                    {
                        session.SimpleAudioVolume.Volume = volume;
                    }
                }
                catch
                {
                    // Process may have exited
                }
            }
        }

        private void SetCurrentAppVolume(float volume)
        {
            var foregroundWindow = GetForegroundWindow();
            GetWindowThreadProcessId(foregroundWindow, out uint processId);

            if (processId == 0) return;

            var sessionManager = defaultDevice.AudioSessionManager;
            var sessions = sessionManager.Sessions;

            for (int i = 0; i < sessions.Count; i++)
            {
                var session = sessions[i];
                if (session.GetProcessID == processId)
                {
                    session.SimpleAudioVolume.Volume = volume;
                    break;
                }
            }
        }

        private void SetUnmappedAppsVolume(float volume)
        {
            // This would require tracking which apps are mapped
            // For now, this is a placeholder for the implementation
            // You would need to pass in the list of mapped processes
        }

        private void SetDeviceVolume(string deviceName, float volume)
        {
            var devices = deviceEnumerator.EnumerateAudioEndPoints(DataFlow.All, DeviceState.Active);
            
            foreach (var device in devices)
            {
                if (device.FriendlyName.ToLower() == deviceName.ToLower())
                {
                    device.AudioEndpointVolume.MasterVolumeLevelScalar = volume;
                    break;
                }
            }
        }

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);
    }
}