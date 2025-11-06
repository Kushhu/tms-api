namespace School.Data.Entities
{
    public class Token : ActiveCreateDeleteUpdate
    {
        public string? AccessToken { get; set; }
        public DateTime AccessExpire { get; set; }
        public string? RefressToken { get; set; }
        public DateTime RefressExpire { get; set; }
        public Guid UserId { get; set; }
    }
}
