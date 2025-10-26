using BlazorChatBot.Models;
using BlazorChatBot.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace BlazorChatBot.Components.Pages
{
    public partial class Home
    {
        //private string _userQuestion = string.Empty;
        //private List<Message> _conversationHistory = new();
        //private bool _isSendingMessage = false;

        //private readonly string _systemMessage = "You are a helpful assistant. Answer the user's questions as best as you can.";

        //protected override async Task OnInitializedAsync()
        //{
        //    _conversationHistory.Add(new Message { role = "system", content = _systemMessage });
        //    await base.OnInitializedAsync();
        //}

        //private async Task HandlerKeyPress(KeyboardEventArgs e)
        //{
        //    if (!string.IsNullOrWhiteSpace(_userQuestion))
        //    {
        //        if (e.Key is not "Enter") return;
        //        await SendMessageAsync(_userQuestion);
        //    }
        //}

        //private async Task SendMessageAsync(string message)
        //{
        //    if (string.IsNullOrWhiteSpace(message)) return;
        //    AddMessageToHistory();
        //    StateHasChanged();
        //    await CreateCompletion();
        //    clearUserInput();   
        //    StateHasChanged();
        //}

        //private void clearUserInput()
        //{
        //    _userQuestion = string.Empty;
        //}

        //private void ClearConversationHistory()
        //{
        //    clearUserInput();
        //    _conversationHistory.Clear();
        //}


        //private async Task CreateCompletion()
        //{
        //    _isSendingMessage = true;
        //    var assistantMessage = await ChatService.OpenAIService(_conversationHistory);
        //    _conversationHistory.Add(assistantMessage);
        //    _isSendingMessage = false;
        //}

        //private void AddMessageToHistory()
        //{
        //    _conversationHistory.Add(new Message { role= "user", content = _userQuestion});

        //}

        //[Inject]
        //public ChatService ChatService { get; set; } = default!;

        //public List<Message> Messages => _conversationHistory.Where(m => m.role is not "system").ToList();




        private string _userQuestion = string.Empty;
        private readonly List<Message> _conversationHistory = new();
        private bool _isSendingMessage;
        private readonly string _chatBotKnowledgeScope = "" +
            "Your name is CsharpBot, You are an assistant that help users learn C#." +
            "When user's question is not related to C# or the .NET framework, reply politely that you can not answer" +
            "format every response in HTML.";

        protected override Task OnInitializedAsync()
        {
            _conversationHistory.Add(new Message { role = "system", content = _chatBotKnowledgeScope });
            return base.OnInitializedAsync();
        }

        private async Task HandleKeyPress(KeyboardEventArgs e)
        {
            if (e.Key is not "Enter") return;
            await SendMessage();
        }

        private async Task SendMessage()
        {
            if (string.IsNullOrWhiteSpace(_userQuestion)) return;
            AddUserQuestionToConversation();
            StateHasChanged();
            await CreateCompletion();
            ClearInput();
            StateHasChanged();
        }

        private void ClearInput() => _userQuestion = string.Empty;

        private void ClearConversation()
        {
            ClearInput();
            _conversationHistory.Clear();
        }

        private async Task CreateCompletion()
        {
            _isSendingMessage = true;
            //var assistantResponse = await OpenAIService.CreateChatCompletion(_conversationHistory);
            var assistantResponse = await ChatService.OpenAIService(_conversationHistory);
            _conversationHistory.Add(assistantResponse);
            _isSendingMessage = false;
        }

        private void AddUserQuestionToConversation()
            => _conversationHistory.Add(new Message { role = "user", content = _userQuestion });

        [Inject]
        public ChatService ChatService { get; set; } = default!;

        public List<Message> Messages => _conversationHistory.Where(c => c.role is not "system").ToList();


    }
}
