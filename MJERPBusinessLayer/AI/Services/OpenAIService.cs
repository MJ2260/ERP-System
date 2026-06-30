using OpenAI;
using OpenAI.Chat;
using MJERPBusinessLayer.AI.Services.Interfaces;
using System;
using System.Configuration;
using System.Threading.Tasks;

namespace MJERPBusinessLayer.AI.Services
{
    public class OpenAIService
        : IOpenAIService
    {
        private readonly OpenAIClient _client;

        public OpenAIService()
        {
            string apiKey =
                ConfigurationManager
                .AppSettings[
                    "OpenAIApiKey"
                ];

            _client =
                new OpenAIClient(
                    apiKey
                );
        }

        public async Task<string>
        GetCompletionAsync(
            string prompt,
            string model
        )
        {
            try
            {
                ChatClient chatClient =
                    _client
                    .GetChatClient(
                        model
                    );

                ChatCompletion completion =
                    await chatClient
                    .CompleteChatAsync(
                        prompt
                    );

                return completion
                    .Content[0]
                    .Text;
            }
            catch (Exception ex)
            {
                return
                    "AI_ERROR: "
                    + ex.Message;
            }
        }
    }
}