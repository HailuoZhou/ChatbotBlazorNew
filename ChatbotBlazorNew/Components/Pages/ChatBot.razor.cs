using ChatbotBlazorNew.Models;
using ChatbotBlazorNew.Services;
using Microsoft.AspNetCore.Components;

namespace ChatbotBlazorNew.Components.Pages
{
    public partial class ChatBot
    {
        private List<Message> messages = new();
        private ChatInput chatInput = new();

        [Inject]
        public ChatService ChatService { get; set; }

        private async Task ClearChat()
        {
            // Clear the chat history
            messages.Clear();
            // Clear the input field
            chatInput.Text = string.Empty;
            StateHasChanged();
        }

        private async Task SendMessage()
        {
            if (string.IsNullOrWhiteSpace(chatInput.Text))
                return;
            // Add the user message to the chat history
            var userMessage = new Message(chatInput.Text, true);
            messages.Add(userMessage);
            // Clear the input field
            chatInput.Text = string.Empty;

            var request = new ChatMessagesRequest
            {
                Messages = messages,
                BenefitType = chatInput.BenefitType.ToString() // Convert enum to string
            };

            // Get the AI response
            var aiResponse = await ChatService.GetChatResponse(request);
            // Add the AI response to the chat history
            messages.Add(aiResponse);
        }

    }
}
