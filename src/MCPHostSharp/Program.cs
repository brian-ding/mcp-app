// See https://aka.ms/new-console-template for more information
using ModelContextProtocol.Client;
using Microsoft.Extensions.AI;
using OllamaSharp;
using static OllamaSharp.OllamaApiClient;
using ModelContextProtocol.Server;
using ModelContextProtocol.Protocol;
using System.Security.Cryptography;


Console.WriteLine("Hello, World!");
IChatClient chatClient = new OllamaApiClient(new Configuration()
{
    Uri = new Uri("http://localhost:11434"),
    Model = "qwen3:0.6b"
});


// var clientTransport = new StdioClientTransport(new StdioClientTransportOptions
// {
//     Name = "Everything",
//     Command = "npx",
//     Arguments = ["-y", "@modelcontextprotocol/server-everything"],
// });

var clientTransport = new SseClientTransport(new SseClientTransportOptions()
{
    Endpoint = new Uri("http://localhost:3001"),
    Name = "MCP Server Sharp"
});


var client = await McpClientFactory.CreateAsync(clientTransport);

// Get available functions.
IList<McpClientTool> tools = await client.ListToolsAsync();
await foreach (var response in chatClient.GetStreamingResponseAsync(
    new ChatMessage(ChatRole.User, "get me the details of the Baboon"),
    new ChatOptions()
    {
        Tools = tools.ToArray()
    }))
{
    Console.Write(response.Text);
}
// // Call the chat client using the tools.
// // Print the list of tools available from the server.
// foreach (var tool in tools)
// {
//     Console.WriteLine($"{tool.Name} ({tool.Description})");
// }

// // Execute a tool (this would normally be driven by LLM tool invocations).
// var result = await client.CallToolAsync(
//     "get_monkey",
//     new Dictionary<string, object?>() { ["message"] = "get me the details of Blue Monkey" },
//     cancellationToken: CancellationToken.None);

// // echo always returns one and only one text content object
// Console.WriteLine(((TextContentBlock)result.Content.First(c => c.Type == "text")).Text);