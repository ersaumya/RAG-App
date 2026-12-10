# RAG App

An enterprise rag application

## Tech Stack

- .Net 10 Web Api
- Angular 22
- Azure Blob Storage
- Microsoft Azure AI Search
- Microsoft Agent Framework
- Microsoft Foundary

## RAG Concepts

RAG =Retrieve, Augment, Generate

### Ingestion Pipeline(once per document)

1. Upload the file to the Azure Blob Storage
2. Extract the text
3. Chunk it
4. Embed every chunk
5. Store the chunk and vectors in Azure AI Search

### Query Pipeline(every message)

1. Rewrite follow up questions
2. Hybrid search(keyword + vectors)
3. The semantic ranker re-rank the top result
4. Grounded prompt with numbered sources
5. Stream the answer with citations