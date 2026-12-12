namespace Loans_Api.Notifications;

public sealed class MessageBirdOptions
{
    public string ApiKey { get; set; } = string.Empty;

    public string Originator { get; set; } = "Loans";

    public bool Enabled { get; set; }

    public int MaxRetries { get; set; } = 3;
}
