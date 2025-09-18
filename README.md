# InfoTrack Search Ranking Application

An ASP.NET Core Web API application with Vue.js SPA frontend that automatically searches Google for keywords and finds the position of a specified URL in the search results.

## 🏗️ Architecture

```
InfoTrack.SearchRanking/
├── src/
│   └── InfoTrack.SearchRanking/
│       ├── Controllers/          # Web API controllers
│       ├── Services/             # Business logic services
│       ├── Models/               # Data models and DTOs
│       ├── Repositories/         # Data access layer
│       └── wwwroot/              # Vue.js SPA frontend
└── README.md                     # Project documentation
```

## 🛠️ Technology Stack

- **Backend**: .NET 8, ASP.NET Core Web API
- **Frontend**: Vue 3, TypeScript, Vite, Tailwind CSS
- **Storage**: In-Memory Repository (easily switchable to database)
- **Scraping**: Custom HTTP client with browser fingerprinting
- **Architecture**: Clean Architecture with Repository Pattern and Dependency Injection

## 🚀 Getting Started

### Prerequisites

- .NET 8 SDK
- Node.js 18+ (for frontend development)

### Installation & Setup

1. **Clone the repository**
```bash
git clone https://github.com/Aron-HD/infotrack-assignment.git
cd infotrack-assignment
```

2. **Frontend Setup**
```bash
cd src/InfoTrack.SearchRanking/wwwroot
npm install
npm run dev
```

3. **Backend Setup**
```bash
cd src/InfoTrack.SearchRanking
cp example.appsettings.json appsettings.Development.json
```

- **IMPORTANT**: Update the `appsettings.Development.json` file with the correct values
  - Go to [https://www.google.co.uk/search?num=100&q=land+registry+search](https://www.google.co.uk/search?num=100&q=land+registry+search)
  - Open the developer tools (F12) 
  - Navigate to the Network tab
  - look for the initial document request on page load (best to clear and refresh the page)
  - Copy the cookie string from the *Request Headers*
  - Update the `appsettings.Development.json` file with the correct values

4. **Backend Run**
```bash
dotnet restore
dotnet build
dotnet run --project InfoTrack.SearchRanking.csproj
```

1. **Access the Application**
   
Open your browser and navigate to:
- **Web Application**: `https://localhost:5001` or `http://localhost:5000`
- **API Health Check**: `https://localhost:5001/api/search/health`

### Configuration

The application configuration is located in `appsettings.json`:

- **Google Scraping Settings**: Configure cookies and baseUrl
- **CORS Settings**: Configure allowed origins for the SPA
- **Logging**: Built-in .NET logging configuration

## 📖 Usage

### Basic Search

1. Enter a search phrase (e.g., "land registry searches")
2. Enter the target URL (e.g., "www.infotrack.co.uk")
3. Browser fingerprint is automatically captured
4. Click "🔍 Search Google Rankings"
5. View real-time results with position data

## 🔧 API Endpoints

### Search Operations
- `POST /api/search` - Perform a new search
- `GET /api/search/history` - Get search history with optional filters
- `GET /api/search/recent` - Get recent searches

### Example API Usage

**Perform Search:**
```bash
curl -X POST "https://localhost:5001/api/search" \
  -H "Content-Type: application/json" \
  -d '{
    "searchPhrase": "land registry searches",
    "targetUrl": "https://www.infotrack.co.uk"
  }'
```

**Get Recent Searches:**
```bash
curl "https://localhost:5001/api/search/recent?count=10"
```

## 🗄️ Data Storage

### In-Memory Repository

The application uses an in-memory repository for fast development and testing:

| Field | Type | Description |
|-------|------|-------------|
| Id | int | Unique identifier |
| SearchPhrase | string | The search phrase used |
| TargetUrl | string | The target URL to find |
| Positions | string | Comma-separated positions found |
| SearchDate | DateTime | When the search was performed |
| ResultCount | int | Number of results processed |
| IsSuccess | bool | Whether the search succeeded |
| ErrorMessage | string | Error details if failed |

**Note**: The repository can easily be switched to a database implementation by changing the service registration in `Program.cs`.

### CORS Configuration

The application is configured to allow SPA frontend access:
- Allowed origins: `http://localhost:3000`, `https://localhost:3000`
- Allows all headers and methods
- Supports credentials

