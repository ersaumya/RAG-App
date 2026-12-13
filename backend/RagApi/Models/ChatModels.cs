using System;
namespace RagApi.Models;

public sealed record ChatRequest(string message);
public sealed record ChatResponse(string answer);

