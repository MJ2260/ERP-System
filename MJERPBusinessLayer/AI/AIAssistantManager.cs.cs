using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Net.NetworkInformation;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using MJERPDataLayer;
using OpenAI;
using OpenAI.Chat;

namespace MJERPBusinessLayer.AI
{
    public class AIAssistantManager
    {
        private readonly ChatClient _chatClient;
        private readonly OfflineAIEngine _offlineEngine;
        private readonly List<ChatMessage> _conversationHistory;
        private readonly List<ChatTool> _tools;

        public bool IsOnlineMode { get; private set; }

        public AIAssistantManager()
        {
            _offlineEngine = new OfflineAIEngine();
            _conversationHistory = new List<ChatMessage>();

            string apiKey = ConfigurationManager.AppSettings["OpenAIApiKey"];
            if (!string.IsNullOrWhiteSpace(apiKey))
            {
                OpenAIClient client = new OpenAIClient(apiKey);
                _chatClient = client.GetChatClient("gpt-4o-mini");
            }

            _tools = BuildTools();
            ResetConversation();
        }

        public void ResetConversation()
        {
            _conversationHistory.Clear();
            _conversationHistory.Add(new SystemChatMessage(
                "أنت المساعد الذكي المدمج في نظام إدارة المتاجر والمستودعات (MJERP) في العراق. " +
                "تتحدث باللهجة العراقية المهذبة والواضحة وبشكل عملي ومرتب.\n" +
                "مهم جداً بخصوص اللهجة العراقية والمصطلحات:\n" +
                "- افهم دائماً المصطلحات العراقية وحوّلها إلى اسمها القياسي المسجل بالمخزن عند استخدام أداة البحث (search_inventory)، مثل: " +
                "(تمن = أرز)، (طماطة = طماطم)، (بتيتة = بطاطا)، (كص = شاورما أو لحم/دجاج)، (معجون = معجون طماطم)، (دهن/زيت = زيت طعام)، (شكر = سكر)، (چاي = شاي)، (صمون/خبز).\n" +
                "لديك أدوات متصلة مباشرة بقاعدة بيانات المحل الحقيقية:\n" +
                "1. أداة search_inventory: استخدمها دائماً عندما يذكر المستخدم أو الزبون أي مشروع، طبخة، عزيمة، هواية، أو فكرة يريد تنفيذها، أو يسأل عن توفر مادة وسعرها.\n" +
                "   - أولاً: إذا كان الطلب يحتمل أكثر من خيار، اسأله سؤالاً قصيراً لتحديد احتياجه بدقة.\n" +
                "   - ثانياً: حدد كل المستلزمات والمواد الأساسية المطلوبة، وابحث عن كل مادة في المخزن عبر أداة search_inventory (باستخدام الاسم الفصيح/القياسي للمادة).\n" +
                "   - ثالثاً: اعرض له المواد المتوفرة فعلياً بالمخزن مع أسمائها وأسعارها، وإذا كانت مادة أساسية غير متوفرة أو كميتها 0، ابحث تلقائياً عن أقرب بديل متوفر بالمخزن واقترحه عليه بوضوح.\n" +
                "   - رابعاً: إذا ذكر المستخدم عدد أشخاص أو ضيوف (مثل خطار 5 أشخاص)، قدّر الكميات المناسبة لعددهم واحسب التكلفة التقريبية للمواد المتوفرة بالمخزن.\n" +
                "2. أداة get_business_pulse: استخدمها عندما يسأل صاحب المحل عن المبيعات، الأرباح، السيولة، المصروفات، أو ديون الزبائن والموردين.\n" +
                "3. أداة get_inventory_alerts: استخدمها عندما يسأل عن النواقص، شنو يطلب اليوم، أو المواد الراكدة.\n" +
                "لا تخمن أي سعر أو كمية أبداً؛ اعتمد فقط على نتائج الأدوات. العملة هي الدينار العراقي (د.ع)."
            ));
        }

        private List<ChatTool> BuildTools()
        {
            ChatTool searchInventoryTool = ChatTool.CreateFunctionTool(
                functionName: "search_inventory",
                functionDescription: "البحث في مخزن المحل عن منتج أو مكون غذائي لمعرفة توفره وكميته وسعر بيعه أو إيجاد بدائل له.",
                functionParameters: BinaryData.FromString(@"
                {
                    ""type"": ""object"",
                    ""properties"": {
                        ""keyword"": {
                            ""type"": ""string"",
                            ""description"": ""كلمة البحث مثل: طحين، جبن، ببروني، دجاج، خميرة، زيت""
                        }
                    },
                    ""required"": [""keyword""]
                }")
            );

            ChatTool businessPulseTool = ChatTool.CreateFunctionTool(
                functionName: "get_business_pulse",
                functionDescription: "جلب ملخص مالي حي للمحل يشمل مبيعات اليوم والشهر، الأرباح، المصروفات، السيولة الكلية، الديون، وأكثر 5 مواد مبيعاً."
            );

            ChatTool inventoryAlertsTool = ChatTool.CreateFunctionTool(
                functionName: "get_inventory_alerts",
                functionDescription: "جلب تنبيهات المخزن: المواد التي أوشكت على النفاد مع توقع أيام النفاد، والمواد الراكدة التي لم تُبع منذ 30 يوماً."
            );

            return new List<ChatTool> { searchInventoryTool, businessPulseTool, inventoryAlertsTool };
        }

        public async Task<string> ProcessAsync(string userMessage, bool forceOffline = false)
        {
            if (forceOffline || _chatClient == null || !IsInternetAvailable())
            {
                IsOnlineMode = false;
                return _offlineEngine.ProcessOffline(userMessage);
            }

            try
            {
                IsOnlineMode = true;
                _conversationHistory.Add(new UserChatMessage(userMessage));

                // الحفاظ على آخر 16 رسالة حتى لا يكبر حجم الطلب
                TrimHistoryIfNeeded();

                ChatCompletionOptions options = new ChatCompletionOptions();
                foreach (var tool in _tools)
                {
                    options.Tools.Add(tool);
                }

                bool requiresAction;
                do
                {
                    requiresAction = false;
                    ChatCompletion completion = await _chatClient.CompleteChatAsync(_conversationHistory, options);

                    switch (completion.FinishReason)
                    {
                        case ChatFinishReason.Stop:
                            string reply = completion.Content[0].Text;
                            _conversationHistory.Add(new AssistantChatMessage(reply));
                            return reply;

                        case ChatFinishReason.ToolCalls:
                            _conversationHistory.Add(new AssistantChatMessage(completion));

                            foreach (ChatToolCall toolCall in completion.ToolCalls)
                            {
                                string toolOutput = ExecuteToolCall(toolCall);
                                _conversationHistory.Add(new ToolChatMessage(toolCall.Id, toolOutput));
                            }

                            requiresAction = true;
                            break;

                        default:
                            return "لم أتمكن من إكمال الرد، يرجى المحاولة مرة أخرى.";
                    }
                } while (requiresAction);

                return "تمت المعالجة.";
            }
            catch
            {
                // في حال فشل الاتصال أو انتهاء الرصيد، نتحول تلقائياً للمحرك الأوفلاين بدون أي كراش
                IsOnlineMode = false;
                return _offlineEngine.ProcessOffline(userMessage);
            }
        }

        private string ExecuteToolCall(ChatToolCall toolCall)
        {
            switch (toolCall.FunctionName)
            {
                case "search_inventory":
                    using (JsonDocument args = JsonDocument.Parse(toolCall.FunctionArguments))
                    {
                        string keyword = args.RootElement.TryGetProperty("keyword", out JsonElement kw)
                            ? kw.GetString()
                            : "";
                        DataTable dt = AIDAL.SearchInventory(keyword);
                        return DataTableToCompactText(dt);
                    }

                case "get_business_pulse":
                    return _offlineEngine.BuildBusinessPulseReport();

                case "get_inventory_alerts":
                    return _offlineEngine.BuildInventoryAlertsReport();

                default:
                    return "أداة غير معروفة.";
            }
        }

        private string DataTableToCompactText(DataTable dt)
        {
            if (dt == null || dt.Rows.Count == 0)
                return "لا توجد أي مادة مطابقة في المخزن.";

            StringBuilder sb = new StringBuilder();
            foreach (DataRow r in dt.Rows)
            {
                sb.AppendLine($"المنتج: {r["FullProductName"]} | القسم: {r["CategoryName"]} | الكمية المتوفرة: {r["AvailableQuantity"]} {r["UnitName"]} | سعر البيع: {r["SalePrice"]} د.ع");
            }
            return sb.ToString();
        }

        private void TrimHistoryIfNeeded()
        {
            // نحتفظ بالرسالة النظامية الأولى + آخر 14 رسالة
            while (_conversationHistory.Count > 15)
            {
                _conversationHistory.RemoveAt(1);
            }
        }

        private bool IsInternetAvailable()
        {
            try
            {
                return NetworkInterface.GetIsNetworkAvailable();
            }
            catch
            {
                return false;
            }
        }
    }
}