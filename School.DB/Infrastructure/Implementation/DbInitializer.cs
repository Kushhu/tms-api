using Microsoft.EntityFrameworkCore;
using School.Data.Entities;
using School.Data.Enums;
using School.DB.Context;
using School.DB.Extentions;
using School.DB.Seeds;

namespace School.DB.Infrastructure
{
    public static class DbInitializer<T> where T : DbContext
    {
        public static void Initialize(T context)
        {
            if (context == null)
            {
                throw new ArgumentNullException(nameof(context));
            }

            var exists = context.DatabaseExists();

            if (exists == DatabaseExistenceState.Exists)
            {
                try
                {
                    context.Database.EnsureCreated();
                }
                catch
                {
                    //This exception will be thrown if the model has changed
                    //if the context model has changed, then run migrations
                    //runAppMigrations(context);
                }
            }
            else
            {
                context.Database.EnsureCreated();
            }

            TenantSeed((context as TenantContext)!);
        }

        public static void TenantSeed(TenantContext context)
        {
            if (context != null)
            {
                new RoleSeed(context).Init();
                new SchoolSeed(context).Init();
                new BloodGroupSeed(context).Init();
                new CastSeed(context).Init();
                new CategorySeed(context).Init();
                new FeeModeSeed(context).Init();
                new FeeTypeSeed(context).Init();
                new GenderSeed(context).Init();
                new ReligionSeed(context).Init();
                new DegreeSeed(context).Init();
                new RelationSeed(context).Init();
                new JobTypeSeed(context).Init();
                new BoardSeed(context).Init();
                new DivisionSeed(context).Init();
                new MediumSeed(context).Init();
                new StreamSeed(context).Init();
                new DesignationSeed(context).Init();
                new LeaveStatusSeed(context).Init();
                new LeaveTimeSlotSeed(context).Init();
                new MailConfigSeed(context).Init();
                new ResultTypeSeed(context).Init();
                //new ActionSeed(context).Init();
                //new PageComponentSeed(context).Init();
                //new PageSeed(context).Init();
                //new MenuTemplateSeed(context).Init();
            }
        }
    }
}
