namespace BlazorChatBot.Models
{
    public class ChatAIResponse
    {
        public Message Message { get; set; } = new Message();
        public string ErrorMessage { get; set; } = string.Empty;
    }
}
