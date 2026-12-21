using Azure.AI.OpenAI;
using Azure.Identity;
using Microsoft.Agents.AI;
using OpenAI.Chat;
using System.Diagnostics.Metrics;

namespace HelloAgent
{
    internal class Program
    {
        static async Task Main(string[] args)
        {

            var endpoint = Environment.GetEnvironmentVariable("FOUNDRY_PROJECT_ENDPOINT")
                ?? throw new InvalidOperationException("Environment variable 'AZURE_OPENAI_ENDPOINT' is not set.");
            string? deploymentName = Environment.GetEnvironmentVariable("AZURE_AI_MODEL_DEPLOYMENT_NAME")
                ?? throw new InvalidOperationException("Environment variable 'AzureAiModelDeploymentName' is not set.");

            AIAgent agent = new AzureOpenAIClient(
                new Uri(endpoint),
                new AzureCliCredential())
                .GetChatClient(deploymentName)
                .AsAIAgent(instructions: "You are a friendly assistant keep your answers brief.");

            Console.WriteLine(await  agent.RunAsync("What is the largest city in india"));
            Console.ReadLine();

        }
    }
}
