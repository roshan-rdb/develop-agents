using Azure.AI.OpenAI;
using Azure.Identity;
using Microsoft.Agents.AI;
using Microsoft.Agents.AI.Hosting.AGUI.AspNetCore;
using Microsoft.Extensions.AI;
using OpenAI.Chat;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// 1. Register AG-UI services
builder.Services.AddHttpClient().AddLogging();
builder.Services.AddAGUIServer();

// 2. Initialize the LLM Chat Client and Define the Backend Agent
var endpoint = Environment.GetEnvironmentVariable("FOUNDRY_PROJECT_ENDPOINT")
            ?? throw new InvalidOperationException("Environment variable 'AZURE_OPENAI_ENDPOINT' is not set.");
string? deploymentName = Environment.GetEnvironmentVariable("AZURE_AI_MODEL_DEPLOYMENT_NAME")
    ?? throw new InvalidOperationException("Environment variable 'AzureAiModelDeploymentName' is not set.");

AIAgent enterpriseAgent = new AzureOpenAIClient(new Uri(endpoint), new AzureCliCredential())
     .GetChatClient(deploymentName)
     .AsAIAgent(
         name: "EnterpriseSupportAgent",
         instructions: "You are a helpful enterprise support agent."
     );

var app = builder.Build();

// Configure the HTTP request pipeline.

// 3. Expose the Agent via the AG-UI Protocol
// This single extension method automatically wires up HTTP POST processing and SSE streaming
app.MapAGUIServer("/agui/support", enterpriseAgent);


app.Run("http://localhost:5000");