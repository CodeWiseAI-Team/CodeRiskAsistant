
using Application.Chat;
using Infrastructure.Tools;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using OpenAI;
using OpenAI.Chat;
using System.ClientModel;
using System.Collections.Generic;

namespace Infrastructure
{
    public class MafAgentService : IChatService
    {
        private readonly AIAgent _agent;

        public MafAgentService(
            WeatherTool weatherTool,
            CurrencyTool currencyTool,
            ProjectSummaryTool projectSummaryTool,
            TopRiskyMethodsTool topRiskyMethodsTool)
        {
            var options = new OpenAIClientOptions
            {
                Endpoint = new Uri("http://localhost:11434/v1/")
            };

            OpenAIClient client = new OpenAIClient(
                new ApiKeyCredential("ollama"),
                options);

            var chatClient = client.GetChatClient("qwen2.5:1.5b");

            _agent = chatClient.AsAIAgent(
                instructions: """
                    You are CodeRisk Assistant.
                    You help users understand their software project analysis results.

                    Use project analysis tools when the user asks about project metrics,
                    analysis summaries or code risks.

                    Always use the provided tool results for numerical information.
                    Never invent analysis values.
                    Answer in the same language as the user.
                    """,
                name: "ChatAssistant",
                tools:
                [
                    AIFunctionFactory.Create(projectSummaryTool.GetProjectSummary),
                    AIFunctionFactory.Create(topRiskyMethodsTool.GetTopRiskyMethods)
                ]
            );
        }

        public async IAsyncEnumerable<string> GetResponseStreamingAsync(
            ChatRequest request,
            [System.Runtime.CompilerServices.EnumeratorCancellation]
            CancellationToken cancellationToken = default)
        {
            var prompt =
                $"The current project ID is {request.ProjectId}. " +
                $"Use this project ID when calling project analysis tools.\n\n" +
                $"User message: {request.Message}";

            await using var enumerator = _agent.RunStreamingAsync(
                prompt,
                cancellationToken: cancellationToken
            ).GetAsyncEnumerator(cancellationToken);

            while (true)
            {
                var hasNext = await enumerator.MoveNextAsync();

                if (!hasNext)
                    break;

                var update = enumerator.Current;

                if (!string.IsNullOrEmpty(update.Text))
                {
                    yield return update.Text;
                }
            }
        }
    }
}
