namespace ChatbotBlazorNew.Models
{
    public class ChatMessagesRequest
    {
        public List<Message> Messages { get; set; } = new List<Message>();
        public string BenefitType { get; set; } = string.Empty;
    }
}
