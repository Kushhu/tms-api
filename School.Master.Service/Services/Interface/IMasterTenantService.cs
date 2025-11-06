using School.Data.Entities;
using School.DB.Context;

namespace School.Master.Services
{
    public interface IMasterTenantService : IMasterService<Tenant, MasterContext>
    {
    }
}
