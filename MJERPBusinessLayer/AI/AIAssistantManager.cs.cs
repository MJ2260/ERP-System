using MJERPBusinessLayer.AI.Models;
using MJERPBusinessLayer.AI.Routing;
using MJERPBusinessLayer.AI.Services;
using System.Threading.Tasks;

namespace MJERPBusinessLayer.AI
{
    public class AIAssistantManager
    {
        private readonly
        IntentAIService
        _intentService;

        private readonly
        AIAssistantRouter
        _router;

        private readonly
        FormattingAIService
        _formatter;

        public
        AIAssistantManager()
        {
            OpenAIService openAI =
                new OpenAIService();

            _intentService =
                new IntentAIService(
                    openAI
                );

            _router =
                new AIAssistantRouter();

            _formatter =
                new FormattingAIService();
        }

        public async
        Task<string>
        ProcessAsync(
            string userMessage
        )
        {
            AIIntent intent =
                await
                _intentService
                .GetIntentAsync(
                    userMessage
                );

            if (
                intent == null
                ||
                !intent.Supported
            )
            {
                return
                    "عذرًا، لم أفهم الطلب.";
            }

            AIExecutionResult result =
                _router.Execute(
                    intent
                );

            if (
                !result.Success
            )
            {
                return
                    "لا توجد بيانات.";
            }

            return
                _formatter
                .FormatResult(
                    intent,
                    result
                );
        }
    }
}