using System.ClientModel;
using Microsoft.Extensions.Options;
using OpenAI;
using OpenAI.Chat;
using RagApi.Options;
using OpenAI.Embeddings;
using OpenAI.Images;

namespace RagApi.Services;

/// <summary> Create clients for the models deployed in Microsoft Foundry ,through OpenAI v1 endpoint.</summary>

public sealed class FoundryClients
{
    private readonly FoundryOptions _options;

    private readonly OpenAIClient _client;
    public FoundryClients(IOptions<FoundryOptions> options)
    {
        _options = options.Value;
        if (!_options.IsConfigured())
        {
            throw new InvalidOperationException("Set Azure Foundry:End Point and Azure Foundry: Api key(user secret) ");
        }

        var endpoint = new Uri(new Uri(_options.Endpoint), "/openai/v1");
        _client = new OpenAIClient(new ApiKeyCredential(_options.ApiKey), new OpenAIClientOptions { Endpoint = endpoint });
    }

    public ChatClient ChatClient => _client.GetChatClient(_options.ChatDeployment);

    public EmbeddingClient EmbeddingClient => _client.GetEmbeddingClient(_options.EmbeddingDeployment);
    public ImageClient ImageClient => _client.GetImageClient(_options.ImageDeployment);

}