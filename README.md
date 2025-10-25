# deej C# - Hardware Volume Mixer

A complete C# rewrite of [deej](https://github.com/omriharel/deej) with enhanced reliability, comprehensive logging, and a modern GUI for Windows.

![deej C# Demo](https://img.shields.io/badge/Platform-Windows-blue) ![.NET 8.0](https://img.shields.io/badge/.NET-8.0-purple) ![License](https://img.shields.io/badge/License-MIT-green)

## 🎯 Why This Rewrite?

The original Go version of deej stopped working reliably on Windows after recent Windows Updates broke CH340 driver compatibility. This C# version:

- ✅ **Works with modern Windows** (10/11 with latest updates)
- ✅ **Auto-detects Arduino** - No manual COM port configuration needed
- ✅ **Better performance** - Optimized for gaming with minimal CPU usage
- ✅ **GUI Settings** - No more manual YAML editing for basic settings
- ✅ **Comprehensive logging** - Full debug logs for troubleshooting
- ✅ **Built-in device reset** - Automatically handles COM port issues
- ✅ **Per-slider calibration** - Compensates for analog potentiometer variations

## ✨ Features

### Volume Control
- **Master volume** - Control system-wide volume
- **Per-application** - Individual volume for each app (Chrome, Spotify, Discord, etc.)
- **Grouped applications** - Control multiple apps with one slider (all games, all chat apps, etc.)
- **Current application** (`deej.current`) - Control whatever app is in focus
- **Unmapped applications** (`deej.unmapped`) - Control everything not assigned to other sliders
- **Microphone input** - Adjust mic input level
- **System sounds** - Control Windows notification sounds
- **Specific audio devices** - Target specific playback/recording devices

### Hardware
- **Auto-detection** - Finds Arduino automatically on startup
- **Device reset** - Built-in USB device reset for reliability
- **Noise reduction** - Configurable filtering (low/default/high)
- **Slider calibration** - Per-slider min/max calibration for perfect 0-100% range
- **Inverted sliders** - Option to flip slider direction
- **Hot-reload config** - Changes apply without restart

### Interface
- **System tray app** - Runs silently in background
- **GUI Settings window** - Configure COM port, baud rate, noise reduction
- **Quick actions** - Detect Arduino, reload config, edit config, open logs
- **Notifications** - Visual feedback for connection status and config changes
- **Comprehensive logging** - Daily log files with full debug info

## 🚀 Quick Start

### Hardware Requirements
- Arduino Nano/Uno/Micro (or compatible with CH340 chip)
- 5x 10kΩ linear slider potentiometers (or any number up to 16)
- USB cable
- Optional: 3D printed enclosure (see [community designs](https://www.thingiverse.com/search?q=deej))

### Software Requirements
- Windows 10/11 (64-bit)
- .NET 8.0 Runtime (included in self-contained builds)

### Installation

1. **Download** the latest release from [Releases](https://github.com/YOUR-USERNAME/deej-csharp/releases)
2. **Extract** `deej.exe` and `config.yaml` to a folder
3. **Flash Arduino** with the sketch from [arduino/deej-5-sliders.ino](arduino/deej-5-sliders.ino)
4. **Run** `deej.exe`
5. **Configure** sliders by editing `config.yaml` or right-click tray icon → "Edit Config"

### Arduino Setup

Upload this sketch to your Arduino:

```cpp
const int NUM_SLIDERS = 5;
const int analogInputs[NUM_SLIDERS] = {A0, A1, A2, A3, A4};

int analogSliderValues[NUM_SLIDERS];

void setup() {
  for (int i = 0; i < NUM_SLIDERS; i++) {
    pinMode(analogInputs[i], INPUT);
  }
  Serial.begin(9600);
}

void loop() {
  updateSliderValues();
  sendSliderValues();
  delay(10);
}

void updateSliderValues() {
  for (int i = 0; i < NUM_SLIDERS; i++) {
    analogSliderValues[i] = analogRead(analogInputs[i]);
  }
}

void sendSliderValues() {
  String builtString = String("");
  for (int i = 0; i < NUM_SLIDERS; i++) {
    builtString += String((int)analogSliderValues[i]);
    if (i < NUM_SLIDERS - 1) {
      builtString += String("|");
    }
  }
  Serial.println(builtString);
}
```

## ⚙️ Configuration

### Basic Configuration (`config.yaml`)

```yaml
slider_mapping:
  0: master                    # Master volume
  1: chrome.exe               # Chrome browser
  2: spotify.exe              # Spotify
  3:                          # Multiple apps on one slider
    - discord.exe
    - slack.exe
  4: deej.unmapped           # Everything else

invert_sliders: false         # Flip slider direction
com_port: COM4                # Auto-detected on startup
baud_rate: 9600
noise_reduction: default      # low, default, or high
```

### Advanced Features

#### Per-Slider Calibration

Compensate for potentiometer variations:

```yaml
slider_calibration:
  0:
    min: 2      # Raw value at bottom position
    max: 1022   # Raw value at top position
  1:
    min: 1
    max: 986
```

Turn each slider to min/max positions and note the raw values in logs to calibrate.

#### Special Targets

- `master` - System master volume
- `mic` - Microphone input level
- `system` - Windows system sounds
- `deej.current` - Currently focused application
- `deej.unmapped` - All apps not assigned to other sliders
- `Speakers (Realtek High Definition Audio)` - Specific audio device by name

## 🛠️ Building from Source

### Prerequisites
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Visual Studio 2022 or VS Code (optional)

### Build Instructions

```bash
# Clone repository
git clone https://github.com/YOUR-USERNAME/deej-csharp.git
cd deej-csharp

# Restore packages
dotnet restore

# Build
dotnet build

# Run
dotnet run
```

### Publish Single Executable

```bash
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

Output: `bin\Release\net8.0-windows\win-x64\publish\deej.exe`

## 🐛 Troubleshooting

### Arduino Not Detected
1. Right-click tray icon → **"Detect Arduino"**
2. Check Device Manager for COM port
3. Try different USB port
4. Reinstall CH340 drivers

### Volume Not Changing
1. Check logs in `logs/deej_YYYY-MM-DD.log`
2. Verify app name in Task Manager (must match config exactly)
3. Ensure app is playing audio (creates audio session)
4. Try `deej.current` slider while app is focused

### Slow Response During Gaming
1. Set `noise_reduction: low` in config
2. Run deej as Administrator (gives higher priority)
3. Close log file if viewing in real-time

### Sliders Don't Reach 0% or 100%
Use per-slider calibration - see [Configuration](#advanced-features) section.

## 📁 Project Structure

```
deej-csharp/
├── Models/
│   └── DeejConfig.cs          # Configuration data models
├── Services/
│   ├── AudioService.cs        # Windows audio control (NAudio)
│   ├── ConfigService.cs       # YAML config management
│   ├── DeviceManager.cs       # Arduino detection & USB reset
│   ├── Logger.cs              # File logging
│   └── SerialService.cs       # Serial communication
├── Forms/
│   └── SettingsForm.cs        # GUI settings window
├── DeejApplication.cs          # Main application & tray icon
├── Program.cs                  # Entry point
└── config.yaml                 # User configuration
```

## 🔧 Key Technologies

- **.NET 8.0** - Cross-platform framework
- **NAudio** - Windows Core Audio API wrapper
- **YamlDotNet** - YAML configuration parsing
- **SerialPortStream** - Reliable serial communication
- **Windows Forms** - GUI and system tray

## 🤝 Contributing

Contributions welcome! Please:

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit changes (`git commit -m 'Add amazing feature'`)
4. Push to branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

## 📝 Known Issues

- `deej.unmapped` may briefly affect apps when they first start playing audio
- Very rapid slider movements may cause brief audio glitches on some systems
- Requires Windows 10/11 (no Windows 7 support due to .NET 8.0)

## 🎖️ Credits

- Original [deej](https://github.com/omriharel/deej) by [@omriharel](https://github.com/omriharel)
- C# rewrite architecture and implementation
- Community testing and feedback

## 📜 License

MIT License - see [LICENSE](LICENSE) file for details.

## 🔗 Links

- [Original deej Project](https://github.com/omriharel/deej)
- [deej Discord Community](https://discord.gg/nf88NJu)
- [Report Issues](https://github.com/YOUR-USERNAME/deej-csharp/issues)

---

**Note:** Remember to block Windows from auto-updating your CH340 driver! See [driver management guide](docs/DRIVER_MANAGEMENT.md) for instructions.
