using ChatbotBlazorNew.Models;
using System.Net.Http.Json;

namespace ChatbotBlazorNew.Services
{
    public class ChatService
    {
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;

        public ChatService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;   
            _configuration = configuration; 
        }

        /// <summary>
        /// you just need to add system message at the top of the msssage, then loop the chain
        /// pass all the messages in the conversation to the AI and get the response
        /// </summary>
        /// <param name="messagechain"></param>
        /// <returns></returns>
        //public async Task<Message> GetResponse(List<Message> messagechain)
        //{
        //    //string response = "";

        //    //OpenAIClient client = new OpenAIClient(
        //    //    new Uri(_configuration.GetSection("Azure")["OpenAIUrl"]!),
        //    //    new AzureKeyCredential(_configuration.GetSection("Azure")["OpenAIKey"]!));


        //    //ChatCompletionsOptions options = new ChatCompletionsOptions();
        //    //options.Temperature = (float)0.7;
        //    //options.MaxTokens = 800;
        //    //options.NucleusSamplingFactor = (float)0.95;
        //    //options.FrequencyPenalty = 0;
        //    //options.PresencePenalty = 0;

        //    //// see the options.Messages -> new chatMessage for systme role
        //    //options.Messages.Add(new ChatMessage(ChatRole.System, SystemMessage));

        //    // then loop the message chain
        //    // if it is request, then it is user
        //    // else if it is reposene, thn add to the messages

        //    // all of chat history will be send it back again to the AI

        //    //foreach (var msg in messagechain)
        //    //{
        //    //    if (msg.IsRequest)
        //    //    {
        //    //        options.Messages.Add(new ChatMessage(ChatRole.User, msg.Body));
        //    //    }
        //    //    else
        //    //    {
        //    //        options.Messages.Add(new ChatMessage(ChatRole.Assistant, msg.Body));
        //    //    }
        //    //}

        //    string response = "This is mock Service to pretend to get response from AI";

        //    Message responseMessage = new Message(response, false);
        //    return responseMessage;
        //}



        public async Task<Message> GetChatResponse(ChatMessagesRequest request)
        {
            // Get the ChatUri from configuration
            var baseUri = _configuration["OpenAI:ChatUri"];
            if (string.IsNullOrEmpty(baseUri))
                throw new InvalidOperationException("ChatUri is not configured.");

            var endpoint = $"{baseUri}/ChatBenefit";

            var response = await _httpClient.PostAsJsonAsync(endpoint, request);
            response.EnsureSuccessStatusCode();

            var message = await response.Content.ReadFromJsonAsync<Message>();
            if (message == null)
                throw new InvalidOperationException("No response from AI endpoint.");
            return message;
        }

    }
}
