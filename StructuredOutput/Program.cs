using Azure.AI.OpenAI;
using Azure.Identity;
using Microsoft.Agents.AI;
using OpenAI.Chat;
using System.Text.Json.Serialization;

// 1. Define the variables we extracted from Microsoft Foundry
var endpoint = Environment.GetEnvironmentVariable("FOUNDRY_PROJECT_ENDPOINT")
    ?? throw new InvalidOperationException("Environment variable 'AZURE_OPENAI_ENDPOINT' is not set.");
string? deploymentName = Environment.GetEnvironmentVariable("AZURE_AI_MODEL_DEPLOYMENT_NAME")
    ?? throw new InvalidOperationException("Environment variable 'AzureAiModelDeploymentName' is not set.");

// 2. Initialize the Agent from AzureOpenAIClient via IChatClient
AIAgent meetingAgent = new AzureOpenAIClient(new Uri(endpoint), new AzureCliCredential())
    .GetChatClient(deploymentName)
    .AsAIAgent(
        name: "MeetingAnalyst",
        instructions: "You are an AI analyst. Extract the topic, action items, and overall sentiment from the provided transcript."
    );

// 3. Execute the Agent with RunAsync<T> for strongly-typed structured output
string transcript = """
    We discussed the Q4 marketing push. Sarah needs to finalize the budget by Tuesday. 
    John will contact the ad agency. Overall, everyone felt very optimistic about the campaign.
    """;
    
Console.WriteLine($"Analyzing Transcript:\n{transcript}\n");

AgentResponse<MeetingAnalysis> response = await meetingAgent.RunAsync<MeetingAnalysis>(transcript);

// 4. Access the strongly-typed Result directly (no manual deserialization needed)
MeetingAnalysis analysis = response.Result;

// 5. Utilize deterministic C# objects
if (analysis != null)
{
    Console.WriteLine($"Full Analysis: {analysis}\n");
    Console.WriteLine($"Topic: {analysis.Topic}");
    Console.WriteLine($"Sentiment: {analysis.Sentiment}");
    Console.WriteLine($"Action Items Count: {analysis.ActionItems?.Length}");
    Console.WriteLine($"Action Items:");
    
    if(analysis.ActionItems == null || analysis.ActionItems.Length == 0)
    {
        Console.WriteLine("No action items found.");
    }
    else if (analysis.ActionItems.Length == 1)
    {
        Console.WriteLine($"- {analysis.ActionItems[0]}");
    }
    else
    {
        foreach (var item in analysis.ActionItems)
        {
            Console.WriteLine($"- {item}");
        }
    }
}


// Data Contract
public record MeetingAnalysis(
    [property: JsonPropertyName("topic")] string Topic,
    [property: JsonPropertyName("actionItems")] string[] ActionItems,
    [property: JsonPropertyName("sentiment")] string Sentiment
);