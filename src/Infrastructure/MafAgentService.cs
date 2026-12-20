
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
        private readonly GetMethodDetailsTool _getMethodDetailsTool;
        public MafAgentService(
            WeatherTool weatherTool,
            CurrencyTool currencyTool,
            ProjectSummaryTool projectSummaryTool,
            TopRiskyMethodsTool topRiskyMethodsTool,
            GetMethodDetailsTool getMethodDetailsTool)
        {
            _getMethodDetailsTool = getMethodDetailsTool;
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
            string prompt;

            if (request.SelectedMethod is not null)
            {
                var selectedMethod = request.SelectedMethod;

                var methodDetails = await _getMethodDetailsTool.GetMethodDetails(
                    selectedMethod.AnalysisId,
                    request.ProjectId,
                    selectedMethod.FilePath,
                    selectedMethod.MethodName,
                    selectedMethod.StartLine);

                if (methodDetails.StartsWith("Belirtilen", StringComparison.Ordinal) ||
                    methodDetails.StartsWith("Analiz", StringComparison.Ordinal))
                {
                    yield return methodDetails;
                    yield break;
                }
                else
                {

                     // Metrikleri doğrudan backend'den kullanıcıya gönder.
                     yield return "**Metot Metrikleri:**\n" + methodDetails +
                                  "\n\n**Açıklama:**\n";

                    // LLM yalnızca açıklama üretsin.
                    prompt =
                        "You are CodeRisk Assistant. " +
                        "Answer the user's question in Turkish. " +
                        "Write only 2 short sentences. " +
                        "Give general advice about code maintainability and readability. " +
                        "Do not interpret, repeat or discuss risk metrics. " +
                        "Do not invent details about the method's source code. " +
                        "Do not use numbers, lists or headings. " +
                        "Avoid repetition.\n\n" +
                        $"User question: {request.Message}";

                }
            }
            else
            {
                prompt =
                    $"The current project ID is {request.ProjectId}. " +
                    $"Use this project ID when calling project analysis tools.\n\n" +
                    $"User message: {request.Message}";
            }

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
