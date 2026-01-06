# MCP Client Application with Ollama Integration

A modern .NET full-stack web application that serves as a Model Context Protocol (MCP) client integrated with Ollama for local LLM capabilities. Chat with your local AI models while accessing tools and resources from MCP servers.

## 🌟 Features

- **💬 AI Chat Interface**: Beautiful, real-time streaming chat with Ollama-powered LLMs
- **🔌 MCP Server Integration**: Connect to Model Context Protocol servers (like Kite MCP)
- **📊 Resource Browser**: Explore and read resources from connected MCP servers
- **🔧 Tool Discovery**: View available tools from MCP servers
- **🎨 Modern UI**: Dark-themed interface with smooth animations and gradients
- **⚡ Real-time Streaming**: See AI responses as they're generated
- **🔄 Model Selection**: Switch between different Ollama models on the fly

## 🏗️ Architecture

### Backend (ASP.NET Core 8.0 Web API)
- **MCP Client Service**: JSON-RPC 2.0 over HTTP for MCP communication
- **Ollama Service**: Integration with local Ollama instance using OllamaSharp
- **RESTful API**: Controllers for chat and MCP operations

### Frontend (Blazor WebAssembly)
- **Chat Interface**: Streaming message display with real-time updates
- **MCP Management**: Server connection and resource browsing
- **Responsive Design**: Modern, dark-themed UI

## 📋 Prerequisites

### Required
- **.NET 8.0 SDK** or later - [Download](https://dotnet.microsoft.com/download)
- **Ollama** - [Installation Guide](https://ollama.ai/)
- **gpt-oss:20b model** (or any other Ollama model)

### Install Ollama Model
```bash
# Pull the gpt-oss:20b model
ollama pull gpt-oss:20b

# Verify installation
ollama list
```

## 🚀 Getting Started

### 1. Clone and Build

```bash
# Navigate to the project directory
cd /Users/kumaragurupathinesathurai/MyDoc/GitHubRepo/Development/Kite_Checking

# Restore dependencies
dotnet restore

# Build the solution
dotnet build
```

### 2. Configuration

The application is pre-configured with:
- **Ollama**: `http://localhost:11434` (default Ollama endpoint)
- **Default Model**: `gpt-oss:20b`
- **MCP Server**: Kite MCP at `https://mcp.kite.trade/mcp`

To modify settings, edit `McpClient.Api/appsettings.json`:

```json
{
  "Ollama": {
    "BaseUrl": "http://localhost:11434",
    "DefaultModel": "gpt-oss:20b"
  },
  "Mcp": {
    "Servers": {
      "kite": {
        "Url": "https://mcp.kite.trade/mcp",
        "Description": "Kite MCP Server"
      }
    }
  }
}
```

### 3. Run the Application

**Option A: Using Visual Studio**
1. Open `McpClient.sln`
2. Set multiple startup projects (both API and Web)
3. Press F5 to run

**Option B: Using Terminal (Recommended)**

Open two terminal windows:

**Terminal 1 - Backend API:**
```bash
cd McpClient.Api
dotnet run
```
The API will start at `https://localhost:7001`

**Terminal 2 - Frontend:**
```bash
cd McpClient.Web
dotnet run
```
The web UI will start at `https://localhost:5001`

### 4. Access the Application

Open your browser and navigate to:
```
https://localhost:5001
```

## 📖 Usage

### Chat with Ollama

1. Navigate to the **Chat** page (default home page)
2. Type your message in the input box
3. Press Enter or click **Send**
4. Watch the AI response stream in real-time
5. Switch models using the dropdown in the header

### Connect to MCP Servers

1. Navigate to **MCP Servers** page
2. Click **Connect** on the Kite server (or any configured server)
3. Once connected, click **Explore Resources** to view available resources
4. Click **View Tools** to see available tools
5. Click **Read** on any resource to view its content

## 🔧 API Endpoints

### Chat Endpoints
- `POST /api/chat/send` - Send a message (non-streaming)
- `POST /api/chat/stream` - Send a message (streaming via SSE)
- `GET /api/chat/models` - List available Ollama models
- `GET /api/chat/default-model` - Get default model

### MCP Endpoints
- `GET /api/mcp/servers` - List configured servers
- `POST /api/mcp/connect/{serverName}` - Connect to a server
- `GET /api/mcp/{serverName}/resources` - List resources
- `GET /api/mcp/{serverName}/resources/read?uri={uri}` - Read resource
- `GET /api/mcp/{serverName}/tools` - List available tools
- `POST /api/mcp/{serverName}/tools/call` - Invoke a tool
- `GET /api/mcp/{serverName}/prompts` - List prompts

## 🎨 Customization

### Adding More MCP Servers

Edit `appsettings.json` in the API project:

```json
{
  "Mcp": {
    "Servers": {
      "kite": {
        "Url": "https://mcp.kite.trade/mcp",
        "Description": "Kite MCP Server"
      },
      "myserver": {
        "Url": "https://your-mcp-server.com/mcp",
        "Description": "My Custom MCP Server"
      }
    }
  }
}
```

### Changing the Default Model

Edit the `Ollama:DefaultModel` setting in `appsettings.json`:

```json
{
  "Ollama": {
    "DefaultModel": "llama3.2"
  }
}
```

### Customizing the UI Theme

Edit the CSS variables in `McpClient.Web/wwwroot/css/app.css`:

```css
:root {
    --primary-color: #6366f1;
    --background: #0f172a;
    --surface: #1e293b;
    /* ... more variables */
}
```

## 🛠️ Development

### Project Structure

```
Kite_Checking/
├── McpClient.sln
├── McpClient.Api/              # Backend Web API
│   ├── Controllers/            # API controllers
│   ├── Models/                 # Data models
│   │   ├── Mcp/               # MCP protocol models
│   │   └── Ollama/            # Ollama models
│   ├── Services/              # Business logic
│   │   ├── McpClientService.cs
│   │   └── OllamaService.cs
│   ├── Program.cs
│   └── appsettings.json
└── McpClient.Web/             # Blazor WebAssembly
    ├── Pages/                 # Razor pages
    │   ├── Index.razor        # Chat page
    │   └── McpServers.razor   # MCP management
    ├── Services/              # Client services
    ├── Models/                # Client models
    ├── Shared/                # Shared components
    └── wwwroot/css/           # Styles
```

### Technologies Used

- **Backend**: ASP.NET Core 8.0, OllamaSharp
- **Frontend**: Blazor WebAssembly, HTML/CSS
- **Protocol**: JSON-RPC 2.0 (MCP), REST API
- **LLM**: Ollama (gpt-oss:20b)

## 🐛 Troubleshooting

### Ollama Connection Issues

```bash
# Check if Ollama is running
curl http://localhost:11434/api/version

# Start Ollama if not running
ollama serve
```

### CORS Errors

Ensure the backend API URL in `McpClient.Web/Program.cs` matches your API endpoint:
```csharp
BaseAddress = new Uri("https://localhost:7001")
```

### Port Conflicts

If ports 7001 or 5001 are in use, modify:
- Backend: `McpClient.Api/Properties/launchSettings.json`
- Frontend: `McpClient.Web/Properties/launchSettings.json`

## 📝 License

This project is provided as-is for educational and development purposes.

## 🤝 Contributing

Feel free to submit issues, fork the repository, and create pull requests for any improvements.

## 📧 Support

For questions or issues, please create an issue in the repository.

---

**Built with ❤️ using .NET, Blazor, and Ollama**
