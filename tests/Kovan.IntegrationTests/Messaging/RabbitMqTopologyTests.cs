using System.Text;
using Kovan.Infrastructure.Messaging;
using RabbitMQ.Client;
using Testcontainers.RabbitMq;

namespace Kovan.IntegrationTests.Messaging;

public sealed class RabbitMqTopologyTests
{
    [Fact]
    public async Task Topology_ShouldRouteMessageToExecutionQueue()
    {
        // Arrange
        var cancellationToken =
            TestContext.Current.CancellationToken;

        await using var container =
            new RabbitMqBuilder("rabbitmq:4.4.2-management")
                .WithUsername("kovan_test")
                .WithPassword(Guid.NewGuid().ToString("N"))
                .Build();

        await container.StartAsync(cancellationToken);

        var connectionFactory = new ConnectionFactory
        {
            Uri = new Uri(container.GetConnectionString())
        };

        var topology = new RabbitMqTopology(connectionFactory);

        await topology.InitializeAsync(cancellationToken);

        await using var connection =
            await connectionFactory.CreateConnectionAsync(
                cancellationToken);

        var channelOptions = new CreateChannelOptions(
            publisherConfirmationsEnabled: true,
            publisherConfirmationTrackingEnabled: true);

        await using var channel =
            await connection.CreateChannelAsync(
                channelOptions, cancellationToken);

        const string expectedMessage = "kovan-test-message";

        // Act
        await channel.BasicPublishAsync(
            exchange: RabbitMqTopology.ExchangeName,
            routingKey: RabbitMqTopology.RoutingKey,
            mandatory: true,
            basicProperties: new BasicProperties
            {
                Persistent = true
            },
            body: Encoding.UTF8.GetBytes(expectedMessage),
            cancellationToken: cancellationToken);

        var message = await channel.BasicGetAsync(
            queue: RabbitMqTopology.QueueName,
            autoAck: false,
            cancellationToken: cancellationToken);

        // Assert
        Assert.NotNull(message);

        var actualMessage =
            Encoding.UTF8.GetString(message.Body.ToArray());

        Assert.Equal(expectedMessage, actualMessage);

        await channel.BasicAckAsync(
            message.DeliveryTag,
            multiple: false,
            cancellationToken: cancellationToken);
    }
}