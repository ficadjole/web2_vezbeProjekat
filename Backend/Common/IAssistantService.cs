using Microsoft.ServiceFabric.Services.Remoting;


namespace Common
{
    public interface IAssistantService : IService
    {
        Task<string> GetAssistantResponse(string userInput);
    }
}
