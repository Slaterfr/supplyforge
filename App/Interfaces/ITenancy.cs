namespace SupplyForge.App.Interfaces
{
    public interface ITenantInterface
    {
        public Guid CompanyId { get; }
    }
    public interface ICurrentUser
    {
        public Guid UserId { get; }
        public Guid CompanyId { get; }
    }
}
