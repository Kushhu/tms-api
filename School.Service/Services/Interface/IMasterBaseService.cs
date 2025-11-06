
using School.Data.Entities;
using School.Data.Responses;

namespace School.Tenant.Service.Services.Interface
{
    public interface IMasterBaseService
    {
        Task<Response<MasterBaseResult>> GetAll();
        Task<Response<List<BloodGroup>>> GetBloodGroup();
        Task<Response<List<Degree>>> GetDegree();
        Task<Response<List<Relation>>> GetRelation();
        Task<Response<List<JobType>>> GetJobTypes();
        Task<Response<List<Cast>>> GetCast();
        Task<Response<List<Gender>>> GetGender();
        Task<Response<List<Religion>>> GetReligion();
        Task<Response<List<Category>>> GetCategory();
        Task<Response<List<AccountType>>> GetAccountType();
        Task<Response<List<FeeType>>> GetFeeType();

        Task<Response<List<FeeMode>>> GetFeeMode();

        Task<Response<List<Designation>>> GetDesignation();
        Task<Response<List<LeaveDuration>>> GetLeaveDuration();
        Task<Response<List<ResultType>>> GetResultType();
        Task<Response<List<EducationYear>>> GetEducationYear();
        Task<Response<List<LeaveStatus>>> GetLeaveStatus();
        Task<Response<List<LeaveTimeSlot>>> GetLeaveTimeSlot();
        Task<Response<List<LeaveType>>> GetLeaveType();


    }
}
