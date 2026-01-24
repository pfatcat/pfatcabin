# Off-Grid Cabin Monitor (iOS/Android app)

Runs the cabin monitor **on your phone**—no web server or browser. Data is fetched from the Weather and Solar APIs directly by the app when you have a network connection.

## Requirements

### For iOS (iPhone)

1. **Mac with Xcode**  
   Apple requires building iOS apps on a Mac. You can use:
   - A physical Mac, or  
   - A cloud Mac (e.g. MacStadium, or a Mac build agent)

2. **.NET MAUI workload**
   ```bash
   dotnet workload install maui
   ```

3. **Apple Developer account** ($99/year)  
   Needed to run the app on a **physical** iPhone.  
   For the simulator, an Apple ID is enough.

### For Android (optional, for testing on Windows)

- .NET MAUI workload (same as above)  
- Android SDK (via Visual Studio or `dotnet workload install android`)

---

## 1. Configure API keys

Edit `appconfig.json` in the project root and add your real values (same shape as the web app’s `appconfig.json`):

- **WeatherConfig**: Ambient Weather API keys and device MAC
- **SolarConfig**: Solarman API credentials and device serial

Keep this file out of version control if it contains secrets.

---

## 2. Build and run

### iOS (on a Mac)

```bash
cd OffGridCabin.Maui
dotnet build -f net9.0-ios
dotnet run -f net9.0-ios
```

To run on a **device** (not simulator):

- In Xcode: set your **Team** and **Signing** for the `OffGridCabin.Maui` target.
- Connect the iPhone and choose it as the run target, or:

```bash
dotnet run -f net9.0-ios -t:run
```

### Android (e.g. on Windows)

```bash
dotnet build -f net9.0-android
dotnet run -f net9.0-android
```

---

## 3. Install on your iPhone

1. Build the app on a Mac targeting `net9.0-ios` as above.
2. In Xcode: **Product → Destination** → your connected iPhone.
3. **Product → Run** (or `Cmd+R`).
4. On the iPhone: if required, go to **Settings → General → VPN & Device Management** and trust your developer certificate.

The app will appear on the home screen. Open it; it will call the Weather and Solar APIs when the device is online. No browser or webpage is involved.

---

## Troubleshooting

- **“No templates found” / MAUI not recognized**  
  Run: `dotnet workload install maui`

- **“Cannot build for iOS on this machine”**  
  iOS builds must be done on macOS with Xcode.

- **App shows “Error” or “Data unavailable”**  
  Check `appconfig.json` (Weather + Solar keys and device IDs) and that the device has internet when the app loads.

- **`index.html` or CSS not loading**  
  Ensure `wwwroot` (and `wwwroot/index.html`, `wwwroot/css/app.css`) are included in the project. The `Microsoft.AspNetCore.Components.WebView.Maui` package usually picks these up; if not, add them as `Content` or `MauiAsset` in the `.csproj`.
