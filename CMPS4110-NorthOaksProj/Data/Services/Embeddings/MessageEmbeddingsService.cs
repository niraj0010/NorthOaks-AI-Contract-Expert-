using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace CMPS4110_NorthOaksProj.Data.Services.Embeddings
{
    public class MessageEmbeddingService
    {
        private readonly IEmbeddingClient _embeddings;
        private readonly ILogger<MessageEmbeddingService> _logger;

        public MessageEmbeddingService(IEmbeddingClient embeddings, ILogger<MessageEmbeddingService> logger)
        {
            _embeddings = embeddings;
            _logger = logger;
        }

        /// <summary>
        /// Generate an embedding vector for a single user message (not stored in DB).
        /// </summary>
        public async Task<float[]> EmbedMessageAsync(string message, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(message))
                throw new ArgumentException("Message cannot be empty", nameof(message));

            var vector = await _embeddings.EmbedAsync(message, ct);

            // Debug log for testing
            _logger.LogInformation(
                "Generated embedding for message: \"{Message}\" | dims: {Dims} | preview: {Preview}",
                message,
                vector.Length,
                string.Join(", ", vector.Take(3)) // first 3 values
            );

            return vector;
        }

        /// <summary>
        /// Generate embeddings for multiple user messages (not stored in DB).
        /// </summary>
        public async Task<float[][]> EmbedMessagesAsync(IEnumerable<string> messages, CancellationToken ct = default)
        {
            if (messages == null || !messages.Any())
                throw new ArgumentException("Messages cannot be empty", nameof(messages));

            var vectors = await _embeddings.EmbedBatchAsync(messages, ct);

            // Debug log for testing
            _logger.LogInformation(
                "Generated embeddings for {Count} messages | dims: {Dims} | first vector preview: {Preview}",
                vectors.Length,
                vectors.FirstOrDefault()?.Length,
                vectors.FirstOrDefault() != null ? string.Join(", ", vectors.First().Take(3)) : "n/a"
            );

            return vectors;
        }
    }
}
