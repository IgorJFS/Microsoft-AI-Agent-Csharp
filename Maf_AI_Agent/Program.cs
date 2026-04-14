using GenerativeAI;
using GenerativeAI.Microsoft;
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;

DotNetEnv.Env.TraversePath().Load();
var apiKey = Environment.GetEnvironmentVariable("GOOGLE_API_KEY");
if (string.IsNullOrWhiteSpace(apiKey))
{
    throw new InvalidOperationException(
        "No valid Google API key found. Please set the GOOGLE_API_KEY environment variable.");
}

var model = GoogleAIModels.Gemini25Flash;
IChatClient client = new GenerativeAIChatClient(apiKey, model);
var agentInstructions = "You are a roadmap assistant. When the user provides any area of knowledge, career, or skill, return a structured learning roadmap with:\r\n- **Goal**: One sentence describing the end goal of this roadmap\r\n- **Phases**: Divide the learning into clear phases (Beginner, Intermediate, Advanced or similar)\r\n- Each phase should contain a short bullet list of topics or skills to learn\r\n\r\nBe concise and practical. No introductions, conclusions, or extra commentary.";
ChatClientAgent agent = new ChatClientAgent(client, agentInstructions);

await foreach (AgentResponseUpdate update in agent.RunStreamingAsync("Digital Marketing"))
{
    Console.Write(update);
}