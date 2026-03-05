namespace LinkUp.Application.Interfaces;

public class EmailRequestDto
{
    public string To { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string BodyHtml { get; set; } = string.Empty;
}

public interface IEmailService
{
    Task SendAsync(EmailRequestDto request);
}