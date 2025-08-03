import 'package:mcp_client_flutter/services/azure_openai_provider.dart';
import 'package:mcp_llm/mcp_llm.dart';
import 'package:mcp_client/mcp_client.dart' as mcp;

Future<String> run() async {
  // Create McpLlm instance
  final mcpLlm = McpLlm();

  // Register LLM provider
  mcpLlm.registerProvider('openai', AzureOpenAiProviderFactory());

  // Create MCP client
  final mcpClient = mcp.McpClient.createClient(
    mcp.McpClientConfig(
      name: 'mcp_client_flutter',
      version: '1.0.0',
      capabilities: mcp.ClientCapabilities(roots: true, rootsListChanged: true, sampling: true),
    ),
  );

  // Create transport
  final transport = await mcp.McpClient.createStreamableHttpTransport(
    baseUrl: 'http://localhost:3001',
    // headers: {'Authorization': 'Bearer your_token'},
  );

  // Connect to MCP server
  await mcpClient.connectWithRetry(transport.get(), maxRetries: 3, delay: const Duration(seconds: 2));

  // Create LlmClient with MCP client integration
  final llmClient = await mcpLlm.createClient(
    providerName: 'openai',
    config: LlmConfiguration(apiKey: '', model: 'gpt-4.1', baseUrl: ''),
    mcpClient: mcpClient, // Connect MCP client
    systemPrompt: 'You are a helpful assistant with access to various tools.',
  );

  // // Now you can use llmClient to interact with AI and tools
  final resposne = await llmClient.chat('get me detail of the monkey Baboon', enableTools: true);
  print(resposne.text);

  return resposne.text;
}
