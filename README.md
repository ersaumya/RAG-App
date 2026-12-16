# RAG App

An enterprise rag application

<img width="1279" height="677" alt="image" src="https://github.com/user-attachments/assets/edf621cc-de2e-4c4a-95b7-3db6c595ccad" />
<img width="1280" height="680" alt="image" src="https://github.com/user-attachments/assets/396d8a11-ff9b-426a-b6bb-97eb24f8ed16" />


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

# Azure setup

| Resourse | Name |
|---|---|
| Resource group | rg-ragapp |
| Microsoft Foundry | foundry-ragapp(swedencentral region) |
| Default project | proj-default |

EndPoint= https://foundry-ragapp.openai.azure.com/

## Model Deployment

| Deployment Name | Used for |
|---|---|
| gpt-4.1-mini | chart,query rewriting,tool calling,text-image |
| text-embedding-3-small | converts text into numerical vectors |
| gpt-image-1-mini | image generation |

## Azure AI Search

| Settings | Value |
|---|---|
| Services | search-ragapp(free tier) |
| EndPoint | https://search-ragapp.search.windows.net |
| Indexes | created by .Net code |

## Azure Blob Storage

| Settings | Value |
|---|---|
| Storage account | stragapp(Standard,LRS) |
| Containers | document,images,generated(create by code) |
| Soft delete | on,7 days(the indexer use it to detect deleted files) |
