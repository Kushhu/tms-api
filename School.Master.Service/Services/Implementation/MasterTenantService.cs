using School.Data.Entities;
using School.DB.Context;
using School.Repository;

namespace School.Master.Services
{
    public class MasterTenantService : MasterService<Tenant, MasterContext>, IMasterTenantService
    {
        public MasterTenantService(IRepository<Tenant, MasterContext> tenantRepository) : base(tenantRepository)
        {
            
        }
    }
}
