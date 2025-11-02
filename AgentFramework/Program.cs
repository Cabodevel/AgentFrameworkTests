using AgentFramework.Abstractions;
using Microsoft.Extensions.Configuration;

var builder = new ConfigurationBuilder()
    .AddEnvironmentVariables();

_ = builder.Build();

var types = GetSamples();
var selectedSample = Console.ReadLine();

do
{
    if(int.TryParse(selectedSample, out var sampleIndex)
    && types.ContainsKey(sampleIndex))
    {
        Console.Clear();
        await ((IRunnableSample)Activator.CreateInstance(types[sampleIndex]!)!).RunAsync();
    }
    else
    {
        Console.WriteLine("Wrong number");
    }
    Console.WriteLine();
    Console.WriteLine("Press any key to continue");
    Console.ReadKey();

    WriteSamples(types);
    selectedSample = Console.ReadLine();
} while(string.Equals(selectedSample, "exit", StringComparison.InvariantCultureIgnoreCase));

static Dictionary<int, Type> GetSamples()
{
    var runnableType = typeof(IRunnableSample);
    var sampleIndex = 0;
    var types = AppDomain.CurrentDomain.GetAssemblies()
        .SelectMany(s => s.GetTypes())
        .Where(p =>
            !p.IsInterface
            && !p.IsAbstract
            && runnableType.IsAssignableFrom(p))
        .ToDictionary(x => ++sampleIndex, y => y);
    WriteSamples(types);

    return types;
}

static void WriteSamples(Dictionary<int, Type> types)
{
    Console.Clear();
    Console.WriteLine("Please select a sample:");

    foreach(var type in types)
    {
        Console.WriteLine($"{type.Key} {type.Value.Name}");
    }
}