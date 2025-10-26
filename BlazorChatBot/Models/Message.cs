namespace BlazorChatBot.Models
{
    public class Message
    {
        public string role { get; set; }
        public string content { get; set; }
         
        public bool IsUser => role == "user";
      
        public string BenefitType { get; set; }
    }
}
