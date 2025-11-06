using School.Core.Extention;
using School.Data.Constants;
using School.Data.Enums;
using School.Data.Helpers;
using School.Data.ViewModels;
using School.JWT;
using System.ComponentModel.DataAnnotations;

namespace School.Tenant.Service.Extentions
{
    public static class SchoolExtention
    {
        public static void Validate(this SchoolVm model)
        {
            BaseExtension.ToValidate(model);

            if (!string.IsNullOrEmpty(model.Email) && !Utility.IsValidEmail(model.Email))
            {
                throw new ValidationException(Message.EmailValidationError);
            }
        }

        public static Data.Entities.School ToEntity(this SchoolVm model, DbTransaction transaction, ICallerService callerService)
        {
            Data.Entities.School school = model;

            if (transaction.Equals(DbTransaction.Create))
            {
                school.TenantId = Guid.NewGuid();
                school.CreatedBy = callerService.UserUid;
            }
            else if (transaction.Equals(DbTransaction.Update))
            {
                school.UpdatedBy = callerService.UserUid;
            }
            
            return school;
        }
    }
}
