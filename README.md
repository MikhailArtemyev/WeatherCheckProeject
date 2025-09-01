# Weather Forecast API

> **Note: This was my first ever C# project and programming project overall. For privacy reasons, I reuploaded this project (originally created in June 2023)**

A C# web application that scrapes weather data from the Met Office website for Bournemouth and provides it through a simple REST API. This project consists of a Selenium-based data scraper and an ASP.NET Core web API.

## Project Structure

```
WeatherCheck/
├── ForecastViewer/                 # Main web API project
│   ├── Properties/
│   ├── wwwroot/                   # Static files
│   ├── ConfigItems.cs             # Configuration model
│   ├── DataBlock.cs               # Weather data model
│   ├── Program.cs                 # Main API application
│   ├── appsettings.json          # App settings
│   └── ForecastViewer.csproj     # Project file
├── SeleniumProject/               # Web scraping component
│   ├── Helper.cs                  # Helper utilities
│   ├── UnitTest1.cs              # Main scraping logic
│   ├── Usings.cs                 # Global using statements
│   └── SeleniumProject.csproj    # Test project file
├── config.json                    # Database configuration
└── WeatherCheck.sln              # Solution file
```

## Features

- **Web Scraping**: Automatically scrapes 7-day weather forecast from Met Office
- **Data Storage**: Stores weather data in SQL Server database
- **REST API**: Provides weather data via HTTP endpoints
- **Date-based Queries**: Retrieve weather information for specific dates

## Prerequisites

- .NET 6.0 or later
- SQL Server (LocalDB or full instance)
- Chrome browser (for Selenium WebDriver)
- ChromeDriver executable

## Setup

### 1. Database Setup

Create a SQL Server database with the following structure:

```sql
CREATE DATABASE weather;
USE weather;

CREATE TABLE weatherInBournemouth (
    Date DATE PRIMARY KEY,
    Mint INT,  -- Minimum temperature
    Maxt INT   -- Maximum temperature
);
```

### 2. Configuration

Create a `config.json` file in the root directory:

```json
{
    "DataSource": "localhost",
    "UserID": "sa",
    "Password": "your_password_here",
    "InitialCatalog": "weather",
    "PathToReader": "C:/path/to/your/project"
}
```

### 3. Install Dependencies

The project uses the following NuGet packages:
- Selenium WebDriver
- Microsoft.Data.SqlClient
- Newtonsoft.Json
- ASP.NET Core

## Usage

### Running the Data Scraper

The scraper is implemented as an xUnit test. To run it:

1. Open the solution in Visual Studio
2. Build the solution
3. Run the test `GettingTheData` in the SeleniumProject

This will:
- Navigate to the Met Office website
- Extract 7-day weather forecast for Bournemouth
- Clear existing data and insert new forecast data into the database

### Starting the Web API

1. Set ForecastViewer as the startup project
2. Run the application
3. The API will be available at `https://localhost:xxxx`

### API Endpoints

#### Get Weather by Date
```
GET /{date}
```

**Parameters:**
- `date` - Date in format that can be parsed by DateTime.TryParse (e.g., "2024-01-15", "15.01.2024")

**Response:**
```json
{
    "date": "2024-01-15T00:00:00",
    "minTemperature": 5,
    "maxTemperature": 12
}
```

**Error Response:**
```json
{
    "message": "No weather information for 15.01.2024. Check if the date submitted is correct (day.month.year)"
}
```

## Data Model

### DataBlock
Represents a single day's weather forecast:
- `Date` - The forecast date
- `Mint` - Minimum temperature (°C)
- `Maxt` - Maximum temperature (°C)

## Technical Details

### Web Scraping Process

1. Opens Chrome browser using Selenium WebDriver
2. Navigates to Met Office forecast page for Bournemouth
3. Extracts temperature data from 7 daily forecast tabs (`tabDay0` through `tabDay6`)
4. Parses temperature strings and formats them for database insertion
5. Executes SQL to clear old data and insert new forecast

### Data Processing

- Temperatures are extracted by splitting strings on the "°" character
- Dates are calculated by adding days to the current date
- All data is batch-inserted using a single SQL command

## Known Issues & Limitations

1. **Web Scraping Dependency**: The scraper relies on Met Office website structure, which may change
2. **Error Handling**: Limited error handling for web element changes
3. **Data Validation**: Minimal validation of scraped temperature data
4. **Single Location**: Currently hardcoded for Bournemouth only
5. **Security**: Database credentials stored in plain text configuration

## Potential Improvements

- Add logging framework (Serilog, NLog)
- Implement retry logic for web scraping failures
- Add data validation and sanitization
- Support for multiple locations
- Implement proper error handling and user-friendly error messages
- Add authentication and rate limiting to API
- Use configuration providers for sensitive data (Azure Key Vault, etc.)
- Add unit tests for API endpoints
- Implement caching to reduce database queries

## Reflection on My First Project

This is my first ever programming project - a learning journey into C# and software development! As such, the code may not follow all best practices, but it represents my initial exploration into:

- Object-oriented programming with C#
- Web scraping with Selenium
- Database operations with SQL Server
- Building REST APIs with ASP.NET Core
- Project structure and organization

While there are many areas for improvement, I'm proud of creating a working end-to-end application that actually solves a real problem - getting weather data in a structured format!

## License

This project is for educational purposes and represents my journey learning C# programming.
