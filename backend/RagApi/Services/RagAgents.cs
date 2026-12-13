using System;
using Microsoft.Agents.AI;
using RagApi.Services;
using OpenAI.Chat;

namespace RagApi.Services;

/// <summary>
/// Our AI agents,Build with Microsoft agent framework.
/// </summary>
public sealed class RagAgents
{
	private const string GeneralInstruction = """
		You are a helpful, precision enterprise assistant.
		Answers questions clearly and concisely, and use markdown when it helps
		If you are unaware ,say so instead of guessing 
		""";


	public AIAgent General { get; }
	public RagAgents(FoundryClients clients)
	{
		General = clients.ChatClient().AsAIAgent(instructions: GeneralInstruction, name: "GeneralAssistance");
	}

}
