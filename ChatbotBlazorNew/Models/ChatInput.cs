namespace ChatbotBlazorNew.Models
{
    public enum BenefitType
    {
        FSA,
        HRA,
        HSA
    }

    public class ChatInput
    {
        public ChatInput()
        {
            Text = string.Empty;
            BenefitType = Models.BenefitType.FSA; // Default value
        }
        public string Text { get; set; } = string.Empty;
        public BenefitType BenefitType { get; set; }
    }
}
