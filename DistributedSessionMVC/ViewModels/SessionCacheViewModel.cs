namespace DistributedSessionMVC.ViewModels
{
    public class SessionCacheViewModel
    {
        public string Id { get; set; }
        public DateTimeOffset? ExpiresAtTime { get; set; }
        public TimeSpan? SlidingExpiration { get; set; }
        public DateTimeOffset? AbsoluteExpiration { get; set; }
        public long SizeInBytes { get; set; }
        public bool IsExpired => ExpiresAtTime < DateTimeOffset.UtcNow;
    }
}
