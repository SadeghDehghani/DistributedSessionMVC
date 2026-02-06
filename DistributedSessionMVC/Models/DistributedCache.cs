namespace DistributedSessionMVC.Models
{
    public class DistributedCache
    {
        public string Id { get; set; } = default!;
        public byte[] Value { get; set; } = default!;
        public DateTimeOffset ExpiresAtTime { get; set; }
        public long? SlidingExpirationInSeconds { get; set; }
        public DateTimeOffset? AbsoluteExpiration { get; set; }
    }
}
