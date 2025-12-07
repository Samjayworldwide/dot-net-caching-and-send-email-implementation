namespace RedisImplementation.Service;

public interface IEmailService
{
    Task<string> SendUsingSmtp();
}