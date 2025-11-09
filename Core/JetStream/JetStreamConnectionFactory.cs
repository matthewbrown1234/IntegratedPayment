using Microsoft.Extensions.Logging;
using NATS.Client.Core;

namespace IntegratedPayment.Core.JetStream;

public class JetStreamConnectionFactory: IJetStreamConnectionFactory
{
    private readonly ILogger<JetStreamConnectionFactory> _logger;
    private readonly string _natsUrl;
    private readonly string _natsUser;
    private readonly string _natsPassword;
    public JetStreamConnectionFactory(IJetStreamConfiguration config, ILogger<JetStreamConnectionFactory> logger)
    {
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        var natsHost = config.NatsHost ?? throw new ArgumentNullException(nameof(config.NatsHost));
        _natsUrl = "nats://" + natsHost;
        _natsUser = config.NatsUser ?? throw new ArgumentNullException(nameof(config.NatsUser));
        _natsPassword = config.NatsPassword ?? throw new ArgumentNullException(nameof(config.NatsPassword));
    }
    public NatsConnection CreateConnection()
    {
        _logger.LogDebug("Creating connection to {0}", _natsUrl);
        var opts = NatsOpts.Default with
        {
            AuthOpts = NatsAuthOpts.Default with
            {
                Username = _natsUser,
                Password = _natsPassword,
            },
            Url = _natsUrl,
            Verbose = true
        };

        return new NatsConnection(opts);
    }
}
