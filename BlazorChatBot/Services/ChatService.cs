using BlazorChatBot.Models;

namespace BlazorChatBot.Services
{
    public class ChatService  
    {
        private readonly HttpClient httpClient;
        private readonly IConfiguration _configuration;
        public ChatService(HttpClient httpClient, IConfiguration configuration)
        {
            this.httpClient = httpClient;
            _configuration = configuration;
        }
        public async Task<Message> OpenAIService(List<Message> questions)
        { 
            // Adjust the endpoint as needed (e.g., "api/ChatBenefit/QueryBenefits")
            var response = await httpClient.PostAsJsonAsync("api/ChatBenefit/QueryBenefits", questions);

            if (response.IsSuccessStatusCode)
            {
                var chatAIResponse = await response.Content.ReadFromJsonAsync<ChatAIResponse>();
                if (chatAIResponse != null && string.IsNullOrEmpty(chatAIResponse.ErrorMessage))
                {
                    return chatAIResponse.Message;
                }
                else
                {
                    // Handle API error message
                    throw new Exception(chatAIResponse?.ErrorMessage ?? "Unknown error from API.");
                }
            }
            else
            {
                // Handle HTTP error
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"API call failed: {response.StatusCode} - {error}");
            }

        }
    }
}
