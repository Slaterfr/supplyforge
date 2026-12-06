using SupplyForge.App.Interfaces;

namespace SupplyForge.App.Services
{
    public sealed class CurrentUser : ICurrentUser
    {
        private readonly IHttpContextAccessor _contextAccessor; 
        
        public CurrentUser(IHttpContextAccessor contextAccessor)
        {
            _contextAccessor = contextAccessor;
        }

        public Guid UserId
        {
            get
            {
                var value = _contextAccessor.HttpContext?.User?.FindFirst("sub")?.Value;
                return Guid.TryParse(value, out var userId) ? userId : Guid.Empty;
            }
        }

        public Guid CompanyId
        {
            get
            {
                var value = _contextAccessor.HttpContext?.User?.FindFirst("company_id")?.Value;
                return Guid.TryParse(value, out var companyId) ? companyId : Guid.Empty;
            }
        }
    }
}
