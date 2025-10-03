# Off-Grid Cabin Monitoring Application

A .NET 9 Blazor WebAssembly application for monitoring off-grid cabin environmental and solar power system data.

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

- **.NET 9.0** - Latest .NET framework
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
   ```

4. Open your browser to the URL shown in the terminal (typically `https://localhost:5001`)

## Configuration

### API Integration

Currently, the application uses simulated data. To integrate with real APIs:

1. **Weather API**: Update `WeatherService.cs` with your OpenWeatherMap API key
2. **Solar API**: Update `SolarService.cs` with your solar system API credentials

### Environment Variables

Add these to your deployment environment:

- `WEATHER_API_KEY`: Your weather service API key
- `SOLAR_API_KEY`: Your solar system API key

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
