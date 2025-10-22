using Microsoft.Extensions.Options;

public class MessageService
{
    private string _greeting;

    public MessageService(IOptions<MessageServiceSettings> options)
    {
        _greeting = options.Value.Greeting;
    }

    public string GetGreeting()
    {
        return _greeting;
    }
}
