namespace AuthTask.Services.Email
{
    public record EmailMessage(string To, string ToName, string Subject, string HtmlBody);
}
