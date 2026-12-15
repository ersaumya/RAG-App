using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.AI;
using RagApi.Models;
using RagApi.Services;

namespace RagApi.Controllers;

[ApiController]
[Route("api/chat")]
public sealed class ChatController(RagAgents agents) : ControllerBase
{
	[HttpPost]
	public async Task<Models.ChatResponse> Chat(ChatRequest request, CancellationToken ct)
	{
		var response = await agents.General.RunAsync(request.Message);
		return new RagApi.Models.ChatResponse(response.Text);
	}

}
