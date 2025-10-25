using System;
using System.IO.Ports;
using System.Linq;
using Deej.Models;

namespace Deej.Services
{
    public class SerialService
    {
        private SerialPort serialPort;
        private DeejConfig config;
        private AudioService audioService;
        private int[] lastValues;
        private int noiseThreshold;

        public SerialService(DeejConfig config, AudioService audioService)
        {
            this.config = config;
            this.audioService = audioService;
            this.noiseThreshold = config.GetNoiseReductionThreshold();
            this.lastValues = new int[16]; // Support up to 16 sliders
        }

        public void UpdateConfig(DeejConfig newConfig)
        {
            this.config = newConfig;
            this.noiseThreshold = config.GetNoiseReductionThreshold();
        }

        public void Start()
        {
            try
            {
                serialPort = new SerialPort(config.ComPort, config.BaudRate)
                {
                    ReadTimeout = 100,
                    WriteTimeout = 100
                };

                serialPort.DataReceived += OnDataReceived;
                serialPort.Open();
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to open serial port {config.ComPort}: {ex.Message}");
            }
        }

        public void Stop()
        {
            if (serialPort != null && serialPort.IsOpen)
            {
                serialPort.Close();
                serialPort.Dispose();
                serialPort = null;
            }
        }

        private void OnDataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                string data = serialPort.ReadLine().Trim();
                ProcessSerialData(data);
            }
            catch (TimeoutException)
            {
                // Normal timeout, ignore
            }
            catch (Exception)
            {
                // Ignore other serial errors
            }
        }

        private void ProcessSerialData(string data)
        {
            var parts = data.Split('|');
            
            for (int i = 0; i < parts.Length; i++)
            {
                if (int.TryParse(parts[i], out int value))
                {
                    // Apply noise reduction
                    if (Math.Abs(value - lastValues[i]) < noiseThreshold)
                    {
                        continue;
                    }

                    lastValues[i] = value;

                    // Convert Arduino value (0-1023) to volume (0.0-1.0)
                    float volume = value / 1023f;

                    // Apply inversion if configured
                    if (config.InvertSliders)
                    {
                        volume = 1.0f - volume;
                    }

                    // Update audio for this slider
                    UpdateSliderVolume(i, volume);
                }
            }
        }

        private void UpdateSliderVolume(int sliderIndex, float volume)
        {
            var processes = config.GetProcessesForSlider(sliderIndex);
            
            foreach (var process in processes)
            {
                audioService.SetVolume(process, volume);
            }
        }
    }
}