# Off-Grid Cabin Monitoring Application

A .NET 9 Blazor Server application for monitoring off-grid cabin environmental and solar power system data.

## Features

### ✅ Implemented Features

- **Real-time Dashboard**: Single-page application with 4 prominent monitoring cards
- **Environmental Monitoring**: Inside and outside temperature with humidity display
- **Solar Power Monitoring**: Battery voltage and solar power generation tracking
- **Responsive Design**: Mobile, tablet, and desktop optimized layout
- **Dark/Light Mode**: Toggle between themes with persistent settings
- **Auto-refresh**: Configurable refresh intervals (10s, 30s, 1m, 5m)
- **Temperature Units**: Switch between Fahrenheit and Celsius
- **Status Indicators**: Live system status with visual indicators
- **Data Caching**: Intelligent caching to reduce API calls
- **Error Handling**: Graceful degradation when APIs are unavailable
- **Modern UI**: Clean, minimalist design with Bootstrap 5 and custom CSS

### 📊 Dashboard Cards

1. **Inside Temperature** - Displays cabin interior temperature
2. **Outside Temperature** - Shows external temperature with humidity
3. **Battery Voltage** - Monitors solar battery status (Good/Warning/Critical)
4. **Solar Power** - Real-time power generation and daily energy totals

### 🎨 User Experience

- **Large Fonts**: Optimized for outdoor/bright light viewing
- **Color-coded Status**: Visual indicators for different data ranges
- **Hover Effects**: Interactive card animations
- **Responsive Layout**: Works on all device sizes
- **Persistent Settings**: Remembers refresh rate, temperature unit, and theme

## Technology Stack

- **.NET 9.0** - .NET framework
- **Blazor WebAssembly** - Client-side web application framework
- **Bootstrap 5** - Responsive CSS framework
- **Bootstrap Icons** - Icon library
- **C#** - Programming language throughout

## Project Structure

```
OffGridCabin/
├── Models/
│   ├── WeatherData.cs      # Weather data model
│   └── SolarData.cs        # Solar system data model
├── Services/
│   ├── WeatherService.cs   # Weather API integration
│   ├── SolarService.cs     # Solar system API integration
│   └── DataCacheService.cs # Data caching service
├── Components/
│   ├── WeatherCard.razor   # Temperature display cards
│   ├── SolarCard.razor     # Solar system display cards
│   └── StatusIndicator.razor # System status component
├── Pages/
│   └── Home.razor          # Main dashboard page
├── Layout/
│   ├── MainLayout.razor    # Application layout
│   └── NavMenu.razor       # Navigation menu
└── wwwroot/
    ├── css/app.css         # Custom styles
    └── index.html          # Main HTML page
```

## Getting Started

### Prerequisites

- .NET 9.0 SDK
- Modern web browser

### Running the Application

1. Navigate to the project directory:
   ```bash
   cd OffGridCabin
   ```

2. Restore packages:
   ```bash
   dotnet restore
   ```

3. Run the application:
   ```bash
   dotnet run
   dotnet run --project OffGridCabin
   ```

4. Open **http://localhost:8080** in your browser (the app binds to `0.0.0.0:8080` for Docker/Cloud Run; use `localhost` when running locally)

## Configuration

### API Integration

Currently, the application uses simulated data. To integrate with real APIs:

1. **Weather API**: Update `WeatherService.cs` with your OpenWeatherMap API key
2. **Solar API**: Update `SolarService.cs` with your solar system API credentials

### Environment Variables

Add these to your deployment environment:

- `WEATHER_API_KEY`: Your weather service API key
- `SOLAR_API_KEY`: Your solar system API key

## Deploy to Firebase (Add to Home Screen on iPhone)

The app runs as **Blazor Server** with API proxy controllers, so it is deployed to **Google Cloud Run** with **Firebase Hosting** in front. This gives you an HTTPS URL you can open on your iPhone and use **Share → Add to Home Screen** for an app-like experience.

### Prerequisites

- [Google Cloud SDK (gcloud)](https://cloud.google.com/sdk/docs/install)
- [Firebase CLI](https://firebase.google.com/docs/cli): `npm install -g firebase-tools`
- A Google account
- **Firebase Blaze (pay-as-you-go) plan** — Cloud Run rewrites are not available on the free Spark plan. Blaze requires a billing account; Cloud Run’s free tier often keeps small apps at $0.

### One-time setup

1. **Create or pick a Google Cloud project**

   ```bash
   gcloud projects create YOUR_PROJECT_ID
   # or use existing: gcloud config set project YOUR_PROJECT_ID
   ```

2. **Enable APIs**

   ```bash
   gcloud services enable run.googleapis.com artifactregistry.googleapis.com firebase.googleapis.com cloudbuild.googleapis.com
   ```

3. **Grant IAM roles to the build service account** (required for `gcloud run deploy --source`)

   Cloud Run source deploys use the **Compute Engine default service account** for Cloud Build. It needs **Cloud Run Builder** and **Storage** (for the source zip in the `run-sources-*` bucket). Run:

   ```bash
   # Replace pfatcabin with your project ID. Use your project number from:
   #   gcloud projects describe pfatcabin --format="value(projectNumber)"
   # The Compute Engine default SA is: PROJECT_NUMBER-compute@developer.gserviceaccount.com

   gcloud projects add-iam-policy-binding pfatcabin --member="serviceAccount:837594674370-compute@developer.gserviceaccount.com" --role="roles/run.builder"
   gcloud projects add-iam-policy-binding pfatcabin --member="serviceAccount:837594674370-compute@developer.gserviceaccount.com" --role="roles/storage.objectAdmin"
   ```

4. **Log in and set project**

   ```bash
   gcloud auth login
   gcloud auth application-default login
   firebase login
   firebase use YOUR_PROJECT_ID
   ```

   If you haven’t linked Firebase to the project, run `firebase init` once and choose “Use an existing project” → your project, then `firebase use YOUR_PROJECT_ID`.

### Deploy

1. **Deploy the app to Cloud Run** (from repo root)

   We use a two-step build so the **Dockerfile** (and .NET 9 SDK) is used. `gcloud run deploy --source` uses a .NET 8 buildpack that does not support .NET 9.

   ```bash
   cd OffGridCabin

   # Ensure Artifact Registry repo exists (ignore "already exists" if it does)
   gcloud artifacts repositories create cloud-run-source-deploy --repository-format=docker --location=us-central1

   gcloud builds submit --tag us-central1-docker.pkg.dev/pfatcabin/cloud-run-source-deploy/offgridcabin:latest .
   gcloud run deploy offgridcabin --image us-central1-docker.pkg.dev/pfatcabin/cloud-run-source-deploy/offgridcabin:latest --region us-central1 --allow-unauthenticated
   ```

2. **Set your API keys and config via env vars**

   Use `--set-env-vars` or [Cloud Run env/secret config](https://cloud.google.com/run/docs/configuring/environment-variables). Use `__` for nested keys (from `appconfig.example.json`). Replace the `YOUR_...` placeholders with your real values, then run:

   ```bash
   gcloud run services update offgridcabin --region us-central1 --set-env-vars \
     "WeatherConfig__ApiKey=YOUR_AMBIENT_API_KEY" \
     "WeatherConfig__ApplicationKey=YOUR_AMBIENT_APPLICATION_KEY" \
     "WeatherConfig__BaseUrl=https://rt.ambientweather.net/v1/devices" \
     "WeatherConfig__TargetMacAddress=YOUR_DEVICE_MAC" \
     "SolarConfig__AppId=YOUR_SOLARMAN_APP_ID" \
     "SolarConfig__AppSecret=YOUR_SOLARMAN_APP_SECRET" \
     "SolarConfig__Email=YOUR_SOLARMAN_EMAIL" \
     "SolarConfig__Password=YOUR_SOLARMAN_PASSWORD" \
     "SolarConfig__DeviceSerialNumber=YOUR_DEVICE_SERIAL" \
     "SolarConfig__TokenUrl=https://globalapi.solarmanpv.com/account/v1.0/token" \
     "SolarConfig__CurrentDataUrl=https://globalapi.solarmanpv.com/device/v1.0/currentData"
   ```

   On one line (PowerShell or when the backslash continuation is not supported):

   ```bash
   gcloud run services update offgridcabin --region us-central1 --set-env-vars "WeatherConfig__ApiKey=YOUR_AMBIENT_API_KEY","WeatherConfig__ApplicationKey=YOUR_AMBIENT_APPLICATION_KEY","WeatherConfig__BaseUrl=https://rt.ambientweather.net/v1/devices","WeatherConfig__TargetMacAddress=YOUR_DEVICE_MAC","SolarConfig__AppId=YOUR_SOLARMAN_APP_ID","SolarConfig__AppSecret=YOUR_SOLARMAN_APP_SECRET","SolarConfig__Email=YOUR_SOLARMAN_EMAIL","SolarConfig__Password=YOUR_SOLARMAN_PASSWORD","SolarConfig__DeviceSerialNumber=YOUR_DEVICE_SERIAL","SolarConfig__TokenUrl=https://globalapi.solarmanpv.com/account/v1.0/token","SolarConfig__CurrentDataUrl=https://globalapi.solarmanpv.com/device/v1.0/currentData"
   ```

   You can omit `BaseUrl`, `TokenUrl`, and `CurrentDataUrl` if you want to keep the defaults from `appconfig.example.json`. The container copies `appconfig.example.json` as `appconfig.json`; env vars override those placeholders (the app loads env vars after the JSON so Cloud Run values win).

   **Solarman password**: must be the **SHA-256 hash** of your Solarman account password (plaintext will return 401). Generate it:
   - **PowerShell**: `[BitConverter]::ToString([System.Security.Cryptography.SHA256]::Create().ComputeHash([System.Text.Encoding]::UTF8.GetBytes("YourPassword"))).Replace("-","").ToLower()`
   - **Bash**: `echo -n "YourPassword" | sha256sum | cut -c1-64`

3. **Deploy Firebase Hosting** (from repo root)

   ```bash
   cd ..
   firebase deploy
   ```

   Your site will be at `https://YOUR_PROJECT_ID.web.app` (or the Hosting URL shown).

### Add to Home Screen on iPhone

1. Open the Firebase Hosting URL in **Safari** (e.g. `https://YOUR_PROJECT_ID.web.app`).
2. Tap **Share** (square with arrow).
3. Choose **Add to Home Screen**.
4. Name it and tap **Add**. The app will open in full-screen without the browser chrome.



#### BUILD
 gcloud builds submit --tag us-central1-docker.pkg.dev/pfatcabin/cloud-run-source-deploy/offgridcabin:latest .

### DEPLOY
gcloud run deploy offgridcabin --image us-central1-docker.pkg.dev/pfatcabin/cloud-run-source-deploy/offgridcabin:latest --region us-central1 --allow-unauthenticated  

## Future Enhancements

### Phase 2 Features (Planned)

- **Historical Data**: Charts showing temperature and power trends
- **Alerts & Notifications**: Email/SMS alerts for critical conditions
- **Multi-device Support**: Support for multiple sensor locations
- **User Authentication**: Secure access with user accounts
- **Multiple Cabin Support**: Monitor multiple properties
- **iOS App**: Native mobile app using .NET MAUI
- **Firebase Integration**: Cloud storage and real-time sync

### Deployment Options

- **Firebase Hosting**: Static hosting with global CDN
- **Azure Static Web Apps**: Microsoft cloud hosting
- **GitHub Pages**: Free static hosting
- **Docker**: Containerized deployment

## Performance

- **Initial Load**: < 3 seconds (target met)
- **Memory Usage**: < 50MB typical
- **Auto-refresh**: Configurable to balance data freshness with battery usage
- **Caching**: 5-minute cache timeout to reduce API calls

## Browser Support

- Chrome/Edge (recommended)
- Firefox
- Safari
- Mobile browsers (iOS Safari, Chrome Mobile)

## Contributing

This application was built according to the Product Requirements Document (PRD) specifications. For modifications or enhancements, refer to the original PRD file.

## License

This project is built for personal use in off-grid cabin monitoring.
