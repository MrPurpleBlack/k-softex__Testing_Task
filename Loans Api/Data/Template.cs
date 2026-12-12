using Loans.proto;

namespace Loans_Api.Data;

public sealed class Template
{
    public NotificationType Type { get; set; }

    public required string TemplateText { get; set; }
}
