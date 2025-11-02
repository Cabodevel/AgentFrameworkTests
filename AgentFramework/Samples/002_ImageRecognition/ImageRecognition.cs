using AgentFramework.Abstractions;
using Azure.AI.OpenAI;
using Azure.Identity;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;

namespace AgentFramework.Samples;

internal class ImageRecognition : IRunnableSample
{
    public async Task RunAsync()
    {
        AIAgent agent = new AzureOpenAIClient(
            new Uri(Environment.GetEnvironmentVariable("OPENAI_URL")!),
          new AzureCliCredential())
            .GetChatClient(Environment.GetEnvironmentVariable("DEPLOYMENT")!)
            .CreateAIAgent(
                name: "VisionAgent",
                instructions: "You are a helpful agent that can analyze images");

        ChatMessage message = new(ChatRole.User, [
        new TextContent("What do you see in this image?"),
        new UriContent("https://upload.wikimedia.org/wikipedia/commons/thumb/d/dd/Gfp-wisconsin-madison-the-nature-boardwalk.jpg/2560px-Gfp-wisconsin-madison-the-nature-boardwalk.jpg", "image/jpeg")
        ]);
        Console.WriteLine(await agent.RunAsync(message));
    }
}
