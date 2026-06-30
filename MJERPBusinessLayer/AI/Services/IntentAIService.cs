using MJERPBusinessLayer.AI.Helpers;
using MJERPBusinessLayer.AI.Models;
using MJERPBusinessLayer.AI.Services.Interfaces;
using System.Text.Json;
using System.Threading.Tasks;

namespace MJERPBusinessLayer.AI.Services
{
    public class IntentAIService
    {
        private readonly
        IOpenAIService
        _openAIService;

        public IntentAIService(
            IOpenAIService
            openAIService
        )
        {
            _openAIService =
                openAIService;
        }

        public async
        Task<AIIntent>
        GetIntentAsync(
            string userMessage
        )
        {
            string prompt =
                PromptBuilder
                .BuildIntentPrompt(
                    userMessage
                );

            string response =
                await
                _openAIService
                .GetCompletionAsync(
                    prompt,
                    "gpt-4.1-mini"
                );

            try
            {
                AIIntent intent =
     JsonSerializer
     .Deserialize<AIIntent>(
         response,
         new JsonSerializerOptions
         {
             PropertyNameCaseInsensitive = true
         }
     );

                return intent;
            }
            catch
            {
                return new AIIntent
                {
                    Supported = false,
                    Confidence = 0,
                    Reason =
                        "json_parse_error"
                };
            }
        }
    }
}