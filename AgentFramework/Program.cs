using AgentFramework.Samples._001_GettingStarted;
using Microsoft.Extensions.Configuration;

var builder = new ConfigurationBuilder()
    .AddEnvironmentVariables();

var configurationRoot = builder.Build();

await new GettingStarted().RunAsync();