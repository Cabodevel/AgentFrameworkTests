using AgentFramework.Abstractions;
using Azure.AI.OpenAI;
using Azure.Identity;
using Microsoft.Agents.AI;
using OpenAI;

namespace AgentFramework.Samples._001_GettingStarted;

internal class GettingStarted : IRunnableSample
{
    public async Task RunAsync()
    {
        AIAgent agent = new AzureOpenAIClient(
          new Uri(Environment.GetEnvironmentVariable("OPENAI_URL")!),
          new AzureCliCredential())
            .GetChatClient("gpt-5-nano")
            .CreateAIAgent(instructions: "You are good at telling jokes.");

        Console.WriteLine(await agent.RunAsync("Tell me a joke about a pirate."));
        Console.ReadKey();
    }
}
