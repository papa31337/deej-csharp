using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using Deej.Services;
using Deej.Models;

namespace Deej
{
    public class DeejApplication : ApplicationContext
    {
        private NotifyIcon trayIcon;
        private ConfigService configService;
        private SerialService serialService;
        private AudioService audioService;
        private FileSystemWatcher configWatcher;

        public DeejApplication()
        {
            InitializeTrayIcon();
            InitializeServices();
            StartServices();
        }

        private void InitializeTrayIcon()
        {
            trayIcon = new NotifyIcon
            {
                Icon = SystemIcons.Application,
                Text = "deej",
                Visible = true,
                ContextMenuStrip = CreateContextMenu()
            };

            trayIcon.DoubleClick += (s, e) => ShowNotification("deej is running", "Double-click to open settings");
        }

        private ContextMenuStrip CreateContextMenu()
        {
            var menu = new ContextMenuStrip();
            
            menu.Items.Add("Reload Config", null, (s, e) => ReloadConfig());
            menu.Items.Add("Edit Config", null, (s, e) => EditConfig());
            menu.Items.Add("-");
            menu.Items.Add("Exit", null, (s, e) => ExitApplication());

            return menu;
        }

        private void InitializeServices()
        {
            try
            {
                configService = new ConfigService();
                audioService = new AudioService();
                serialService = new SerialService(configService.Config, audioService);

                SetupConfigWatcher();
            }
            catch (Exception ex)
            {
                ShowNotification("deej Error", $"Failed to initialize: {ex.Message}", ToolTipIcon.Error);
                ExitApplication();
            }
        }

        private void SetupConfigWatcher()
        {
            var configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.yaml");
            var directory = Path.GetDirectoryName(configPath);

            configWatcher = new FileSystemWatcher(directory)
            {
                Filter = "config.yaml",
                NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.Size
            };

            configWatcher.Changed += (s, e) =>
            {
                System.Threading.Thread.Sleep(100); // Debounce
                ReloadConfig();
            };

            configWatcher.EnableRaisingEvents = true;
        }

        private void StartServices()
        {
            try
            {
                serialService.Start();
                ShowNotification("deej Started", "Hardware mixer is now active");
            }
            catch (Exception ex)
            {
                ShowNotification("deej Error", $"Failed to start: {ex.Message}", ToolTipIcon.Error);
            }
        }

        private void ReloadConfig()
        {
            try
            {
                serialService.Stop();
                configService.Reload();
                serialService.UpdateConfig(configService.Config);
                serialService.Start();
                ShowNotification("Config Reloaded", "Configuration updated successfully");
            }
            catch (Exception ex)
            {
                ShowNotification("Config Error", $"Failed to reload: {ex.Message}", ToolTipIcon.Error);
            }
        }

        private void EditConfig()
        {
            var configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.yaml");
            if (File.Exists(configPath))
            {
                System.Diagnostics.Process.Start("notepad.exe", configPath);
            }
        }

        private void ShowNotification(string title, string message, ToolTipIcon icon = ToolTipIcon.Info)
        {
            trayIcon.ShowBalloonTip(3000, title, message, icon);
        }

        private void ExitApplication()
        {
            serialService?.Stop();
            configWatcher?.Dispose();
            trayIcon.Visible = false;
            trayIcon.Dispose();
            Application.Exit();
        }
    }
}