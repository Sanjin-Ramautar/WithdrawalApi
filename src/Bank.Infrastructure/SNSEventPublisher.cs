using Amazon.SimpleNotificationService;
using Amazon.SimpleNotificationService.Model;
using Bank.Application;
using Bank.Domain;
using Microsoft.Extensions.Logging;

namespace Bank.Infrastructure;

public sealed class SNSEventPublisher : IEventPublisher
{
    private readonly ILogger<SNSEventPublisher> _logger;
    private readonly IAmazonSimpleNotificationService _snsClient;

    public SNSEventPublisher(ILogger<SNSEventPublisher> logger, IAmazonSimpleNotificationService snsClient)
    {
        _logger = logger;
        _snsClient = snsClient;
    }

    public async Task PublishAsync(WithdrawalEvent evt, CancellationToken ct)
    {
        try
        {
            string eventJson = evt.ToJson(); // Convert event to JSON
            string snsTopicArn = "arn:aws:sns:YOUR_REGION:YOUR_ACCOUNT_ID:YOUR_TOPIC_NAME";

            var publishRequest = new PublishRequest
            {
                Message = eventJson,
                TopicArn = snsTopicArn
            };

            PublishResponse publishResponse = await _snsClient.PublishAsync(publishRequest, ct);
            _logger.LogInformation("Event published with MessageId: {MessageId}", publishResponse.MessageId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to publish event");
            throw;
        }
    }
}