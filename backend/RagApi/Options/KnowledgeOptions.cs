namespace RagApi.Options;

/// <summary> Azure AI Search:the endpoint ,admin key and our index name<summary>
public sealed class SearchServiceOptions
{
    public const string Section = "AzureAISearch";
    public string KnowledgeIndexName { get; set; } = "rag-knowledge";
    public string Endpoint { get; set; } = "";
    public string ApiKey { get; set; } = "";

    public bool IsConfigured()
    {
        return !string.IsNullOrWhiteSpace(Endpoint)
        && !string.IsNullOrWhiteSpace(ApiKey)
        && !ApiKey.StartsWith('<');
    }
}

/// <summary> Azure Blob Storage:the source of truth for every document<summary>

public sealed class StorageOptions
{
    public const string Section = "AzureStorage";
    public string ConnectionString { get; set; } = "";
    public string DocumentsContainer { get; set; } = "documents";

    public bool IsConfigured()
    {
        return !string.IsNullOrWhiteSpace(ConnectionString)
        && !ConnectionString.StartsWith('<');
    }
}

/// <summary> Chunking,done by the splitting skill in the indexer.<summary>

public sealed class RagOptions
{
    public const string Section = "Rag";
    public int ChunkSize { get; set; } = 1600;
    public int ChunkOverlap { get; set; } = 250;

    public bool IsConfigured()
    {
        return ChunkSize > 0 && ChunkOverlap >= 0 && ChunkOverlap < ChunkSize;
    }
}