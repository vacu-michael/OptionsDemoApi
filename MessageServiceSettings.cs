using System.ComponentModel.DataAnnotations;

public class MessageServiceSettings
{
    [Required, MinLength(5)]
    public required string Greeting { get; set; }
}
