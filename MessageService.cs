public class MessageService
{
    private string _greeting;

    public MessageService(IConfiguration configuration)
    {
        _greeting = configuration["MessageService:Greeting"] ?? throw new InvalidOperationException("Greeting configuration is missing");
    }

    public string GetGreeting()
    {
        return _greeting;
    }
}
