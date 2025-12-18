namespace LimePos.Domain.Entities
{
    public class UserLog : BaseEntity
    {

        public Guid AppUserId { get; set; }

        public string Message { get; set; }

    }
}
