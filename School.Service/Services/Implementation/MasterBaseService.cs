using School.Data.Constants;
using School.Data.Entities;
using School.Data.Responses;
using School.DB.Context;
using School.JWT;
using School.Repository;
using School.Tenant.Service.Services.Interface;
using System.Net;

namespace School.Tenant.Service.Services.Implementation
{
    
    public class MasterBaseService : IMasterBaseService
    {
        private readonly IRepository<BloodGroup, TenantContext> _bloodGroupRepository;
        private readonly IRepository<Degree, TenantContext> _degreeRepository;
        private readonly IRepository<Relation, TenantContext> _relationRepository;
        private readonly IRepository<JobType, TenantContext> _jobTypeRepository;
        private readonly IRepository<Cast, TenantContext> _castRepository;
        private readonly IRepository<Gender, TenantContext> _genderRepository;
        private readonly IRepository<Religion, TenantContext> _religionRepository;
        private readonly IRepository<Category, TenantContext> _categoryRepository;
        private readonly IRepository<AccountType, TenantContext> _accountTypeRepository;
        private readonly IRepository<FeeMode, TenantContext> _feeModeRepository;
        private readonly IRepository<FeeType, TenantContext> _feeTypeRepository;
        private readonly IRepository<Designation, TenantContext> _designationRepository;
        private readonly IRepository<MasterBaseResult, TenantContext> _iCallerService;
        private readonly IRepository<LeaveDuration, TenantContext> _leaveDurationRepository;
        private readonly IRepository<ResultType, TenantContext> _resultTypeRepository;
        private readonly IRepository<EducationYear, TenantContext> _educationYearRepository;
        private readonly IRepository<LeaveStatus, TenantContext> _leaveStatusRepository;
        private readonly IRepository<LeaveTimeSlot, TenantContext> _leaveTimeSlotRepository;
        private readonly IRepository<LeaveType, TenantContext> _leaveTypeRepository;
        protected readonly ICallerService _callerService;

        public MasterBaseService(
            IRepository<BloodGroup, TenantContext> bloodGroupRepository,
            IRepository<Degree, TenantContext> degreeRepository,
            IRepository<Relation, TenantContext> relationRepository,
            IRepository<JobType, TenantContext> jobTypeRepository,
            IRepository<Cast, TenantContext> castRepository,
            IRepository<Gender, TenantContext> genderRepository,
            IRepository<Religion, TenantContext> religionRepository,
            IRepository<Category, TenantContext> categoryRepository,
            IRepository<AccountType, TenantContext> accountTypeRepository,
            IRepository<FeeType, TenantContext> feeTypeRepository,
            IRepository<FeeMode, TenantContext> feeModeRepository,
            IRepository<Designation, TenantContext> designationRepository,
            IRepository<MasterBaseResult, TenantContext> iCallerService,
            IRepository<LeaveDuration, TenantContext> leaveDurationRepository,
            IRepository<ResultType, TenantContext> resultTypeRepository,
            IRepository<EducationYear, TenantContext> educationYearRepository,
            IRepository<LeaveStatus, TenantContext> leaveStatusRepository,
            IRepository<LeaveTimeSlot, TenantContext> leaveTimeSlotRepository,
            IRepository<LeaveType, TenantContext> leaveTypeRepository,
            ICallerService callerService

            )
        {
            _bloodGroupRepository = bloodGroupRepository;
            _degreeRepository = degreeRepository;
            _relationRepository = relationRepository;
            _jobTypeRepository = jobTypeRepository;
            _castRepository = castRepository;
            _genderRepository = genderRepository;
            _religionRepository = religionRepository;
            _categoryRepository = categoryRepository;
            _accountTypeRepository = accountTypeRepository;
            _feeTypeRepository = feeTypeRepository;
            _feeModeRepository = feeModeRepository;
            _designationRepository = designationRepository;
            _iCallerService = iCallerService;
            _leaveDurationRepository = leaveDurationRepository;
            _resultTypeRepository = resultTypeRepository;
            _educationYearRepository = educationYearRepository;
            _callerService = callerService;
            _leaveStatusRepository = leaveStatusRepository;
            _leaveTimeSlotRepository = leaveTimeSlotRepository;
            _leaveTypeRepository = leaveTypeRepository;

        }

        /// <summary>
        /// Get all master data
        /// </summary>
        /// <returns></returns>
        public async Task<Response<MasterBaseResult>> GetAll()
        {
            return new Response<MasterBaseResult>(
                Status.Succeeded,
                HttpStatusCode.OK,
                String.Empty, new MasterBaseResult()
                {
                    BloodGroupTypes = (await _bloodGroupRepository.GetAllAsync()).Select(x =>
                                            new BloodGroup()
                                            {
                                                Uid = x.Uid,
                                                Name = x.Name,
                                                Code = x.Code,
                                            }).ToList(),
                    Degree = (await _degreeRepository.GetAllAsync()).Select(x =>
                                            new Degree()
                                            {
                                                Uid = x.Uid,
                                                Name = x.Name,
                                                Code = x.Code,
                                            }).ToList(),
                    Relation = (await _relationRepository.GetAllAsync()).Select(x =>
                                            new Relation()
                                            {
                                                Uid = x.Uid,
                                                Name = x.Name,
                                                Code = x.Code,
                                            }).ToList(),
                    JobType = (await _jobTypeRepository.GetAllAsync()).Select(x =>
                                            new JobType()
                                            {
                                                Uid = x.Uid,
                                                Name = x.Name,
                                                Code = x.Code,
                                            }).ToList(),
                    Cast = (await _castRepository.GetAllAsync()).Select(x =>
                                           new Cast()
                                           {
                                               Uid = x.Uid,
                                               Name = x.Name,
                                               Code = x.Code,
                                           }).ToList(),
                    Gender = (await _genderRepository.GetAllAsync()).Select(x =>
                                           new Gender()
                                           {
                                               Uid = x.Uid,
                                               Name = x.Name,
                                               Code = x.Code,
                                           }).ToList(),
                    Religion = (await _religionRepository.GetAllAsync()).Select(x =>
                                           new Religion()
                                           {
                                               Uid = x.Uid,
                                               Name = x.Name,
                                               Code = x.Code,
                                           }).ToList(),
                    Category = (await _categoryRepository.GetAllAsync()).Select(x =>
                                           new Category()
                                           {
                                               Uid = x.Uid,
                                               Name = x.Name,
                                               Code = x.Code,
                                           }).ToList(),
                    AccountType = (await _accountTypeRepository.GetAllAsync()).Select(x =>
                                           new AccountType()
                                           {
                                               Uid = x.Uid,
                                               Name = x.Name,
                                               Code = x.Code,
                                           }).ToList(),
                    FeeType = (await _feeTypeRepository.GetAllAsync()).Select(x =>
                                           new FeeType()
                                           {
                                               Uid = x.Uid,
                                               Name = x.Name,
                                               Code = x.Code,
                                           }).ToList(),
                    FeeMode = (await _feeModeRepository.GetAllAsync()).Select(x =>
                                           new FeeMode()
                                           {
                                               Uid = x.Uid,
                                               Name = x.Name,
                                               Code = x.Code,
                                           }).ToList(),
                    Designation = (await _designationRepository.GetAllAsync()).Select(x =>
                                           new Designation()
                                           {
                                               Uid = x.Uid,
                                               Name = x.Name,
                                               Code = x.Code,
                                           }).ToList(),
                    LeaveDuration = (await _leaveDurationRepository.GetAllAsync()).Select(x =>
                                           new LeaveDuration()
                                           {
                                               Uid = x.Uid,
                                               Name = x.Name,
                                               Code = x.Code,
                                           }).ToList(),
                    ResultType = (await _resultTypeRepository.GetAllAsync()).Select(x =>
                                           new ResultType()
                                           {
                                               Uid = x.Uid,
                                               Name = x.Name,
                                               Code = x.Code,
                                           }).ToList(),
                    EducationYear = (await _educationYearRepository.GetAllAsync()).Select(x =>
                                           new EducationYear()
                                           {
                                               Uid = x.Uid,
                                               Name = x.Name,
                                               StartDate = x.StartDate,
                                               EndDate = x.EndDate,
                                               IsDefault = x.IsDefault,
                                               TenantId = x.TenantId
                                           }).ToList(),
                    LeaveStatus = (await _leaveStatusRepository.GetAllAsync()).Select(x =>
                                          new LeaveStatus()
                                          {
                                              Uid = x.Uid,
                                              Name = x.Name,
                                              TenantId = x.TenantId
                                          }).ToList(),

                    LeaveTimeSlot = (await _leaveTimeSlotRepository.GetAllAsync()).Select(x =>
                                          new LeaveTimeSlot()
                                          {
                                              Uid = x.Uid,
                                              Name = x.Name,
                                              TenantId = x.TenantId
                                          }).ToList(),
                    LeaveType = (await _leaveTypeRepository.GetAllAsync()).Select(x =>
                                          new LeaveType()
                                          {
                                              Uid = x.Uid,
                                              Name = x.Name,
                                              TenantId = x.TenantId,
                                              Code = x.Code,
                                              Count = x.Count,
                                              GenderId = x.GenderId,
                                              DurationId = x.DurationId,
                                              Occurrence = x.Occurrence
                                          }).ToList(),

                });
    }

        /// <summary>
        /// </summary>
        /// <returns></returns>
        public async Task<Response<List<BloodGroup>>> GetBloodGroup()
        {
            return new Response<List<BloodGroup>>(
                Status.Succeeded,
                HttpStatusCode.OK,
                String.Empty, (await _bloodGroupRepository.GetAllAsync()).Select(x =>
                                            new BloodGroup()
                                            {
                                                Uid = x.Uid,
                                                Name = x.Name,
                                                Code = x.Code
                                            }).ToList());
        }

        /// <summary>
        /// </summary>
        /// <returns></returns>
        public async Task<Response<List<Degree>>> GetDegree()
        {
            return new Response<List<Degree>>(
                Status.Succeeded,
                HttpStatusCode.OK,
                String.Empty, (await _degreeRepository.GetAllAsync()).Select(x =>
                                            new Degree()
                                            {
                                                Uid = x.Uid,
                                                Name = x.Name,
                                                Code = x.Code
                                            }).ToList());
        }
        /// <summary>
        /// </summary>
        /// <returns></returns>
        public async Task<Response<List<Relation>>> GetRelation()
        {
            return new Response<List<Relation>>(
                Status.Succeeded,
                HttpStatusCode.OK,
                String.Empty, (await _relationRepository.GetAllAsync()).Select(x =>
                                            new Relation()
                                            {
                                                Uid = x.Uid,
                                                Name = x.Name,
                                                Code = x.Code
                                            }).ToList());

        }
        /// <summary>
        /// </summary>
        /// <returns></returns>
        public async Task<Response<List<JobType>>> GetJobTypes()
        {
            return new Response<List<JobType>>(
                Status.Succeeded,
                HttpStatusCode.OK,
                String.Empty, (await _jobTypeRepository.GetAllAsync()).Select(x =>
                                            new JobType()
                                            {
                                                Uid = x.Uid,
                                                Name = x.Name,
                                                Code = x.Code
                                            }).ToList());
        }
        /// <summary>
        /// </summary>
        /// <returns></returns>
        public async Task<Response<List<Cast>>> GetCast()
        {
            return new Response<List<Cast>>(
                Status.Succeeded,
                HttpStatusCode.OK,
                String.Empty, (await _castRepository.GetAllAsync()).Select(x =>
                                            new Cast()
                                            {
                                                Uid = x.Uid,
                                                Name = x.Name,
                                                Code = x.Code
                                            }).ToList());
        }
        /// <summary>
        /// </summary>
        /// <returns></returns>

        public async Task<Response<List<Gender>>> GetGender()
        {
            return new Response<List<Gender>>(
                Status.Succeeded,
                HttpStatusCode.OK,
                String.Empty, (await _genderRepository.GetAllAsync()).Select(x =>
                                            new Gender()
                                            {
                                                Uid = x.Uid,
                                                Name = x.Name,
                                                Code = x.Code
                                            }).ToList());
        }
        /// <summary>
        /// </summary>
        /// <returns></returns>
        public async Task<Response<List<Religion>>> GetReligion()
        {
            return new Response<List<Religion>>(
                Status.Succeeded,
                HttpStatusCode.OK,
                String.Empty, (await _religionRepository.GetAllAsync()).Select(x =>
                                            new Religion()
                                            {
                                                Uid = x.Uid,
                                                Name = x.Name,
                                                Code = x.Code
                                            }).ToList());
        }
        /// <summary>
        /// </summary>
        /// <returns></returns>
        public async Task<Response<List<Category>>> GetCategory()
        {
            return new Response<List<Category>>(
                Status.Succeeded,
                HttpStatusCode.OK,
                String.Empty, (await _categoryRepository.GetAllAsync()).Select(x =>
                                            new Category()
                                            {
                                                Uid = x.Uid,
                                                Name = x.Name,
                                                Code = x.Code
                                            }).ToList());
        }
        /// <summary>
        /// </summary>
        /// <returns></returns>
        public async Task<Response<List<AccountType>>> GetAccountType()
        {
            return new Response<List<AccountType>>(
                Status.Succeeded,
                HttpStatusCode.OK,
                String.Empty, (await _accountTypeRepository.GetAllAsync()).Select(x =>
                                            new AccountType()
                                            {
                                                Uid = x.Uid,
                                                Name = x.Name,
                                                Code = x.Code
                                            }).ToList());


        }

        /// <summary>
        /// </summary>
        /// <returns></returns>
        public async Task<Response<List<FeeType>>> GetFeeType()
        {
            var feeTypes = await _feeTypeRepository.GetAllAsync();
            var result = new List<FeeType>();
            foreach (var item in feeTypes)
            {
                result.Add(new FeeType() {
                    Uid = item.Uid,
                    Name= item.Name,
                    Code = item.Code
                });
            }

            return new Response<List<FeeType>>(
                Status.Succeeded,
                HttpStatusCode.OK,
                String.Empty, result);
        }

        /// <summary>
        /// </summary>
        /// <returns></returns>
        public async Task<Response<List<FeeMode>>> GetFeeMode()
        {
            return new Response<List<FeeMode>>(
                Status.Succeeded,
                HttpStatusCode.OK,
                String.Empty, (await _feeModeRepository.GetAllAsync()).Select(x =>
                                            new FeeMode()
                                            {
                                                Uid = x.Uid,
                                                Name = x.Name,
                                                Code = x.Code
                                            }).ToList());


        }

        /// <summary>
        /// </summary>
        /// <returns></returns>
        public async Task<Response<List<Designation>>> GetDesignation()
        {
            return new Response<List<Designation>>(
                Status.Succeeded,
                HttpStatusCode.OK,
                String.Empty, (await _designationRepository.GetAllAsync()).Select(x =>
                                            new Designation()
                                            {
                                                Uid = x.Uid,
                                                Name = x.Name,
                                                Code = x.Code
                                            }).ToList());

        }

        /// <summary>
        /// </summary>
        /// <returns></returns>

        public async Task<Response<List<LeaveDuration>>> GetLeaveDuration()
        {
            return new Response<List<LeaveDuration>>(
                Status.Succeeded,
                HttpStatusCode.OK,
                String.Empty, (await _leaveDurationRepository.GetAllAsync()).Select(x =>
                                            new LeaveDuration()
                                            {
                                                Uid = x.Uid,
                                                Name = x.Name,
                                                Code = x.Code
                                            }).ToList());
        }


        /// <summary>
        /// </summary>
        /// <returns></returns>

        public async Task<Response<List<ResultType>>> GetResultType()
        {
            return new Response<List<ResultType>>(
                Status.Succeeded,
                HttpStatusCode.OK,
                String.Empty, (await _resultTypeRepository.GetAllAsync()).Select(x =>
                                            new ResultType()
                                            {
                                                Uid = x.Uid,
                                                Name = x.Name,
                                                Code = x.Code
                                            }).ToList());
        }

        /// <summary>
        /// </summary>
        /// <returns></returns>

        public async Task<Response<List<EducationYear>>> GetEducationYear()
        {
            return new Response<List<EducationYear>>(
                Status.Succeeded,
                HttpStatusCode.OK,
                String.Empty, (await _educationYearRepository.GetAllAsync()).Where(e => e.TenantId.Equals(_callerService.TenantId)).Select(x =>
                                            new EducationYear()
                                            {
                                                Uid = x.Uid,
                                                Name = x.Name,
                                                StartDate = x.StartDate,
                                                EndDate = x.EndDate,
                                                IsDefault = x.IsDefault,
                                                TenantId = x.TenantId
                                            }).ToList());
        }

        public async Task<Response<List<LeaveStatus>>> GetLeaveStatus()
        {
            return new Response<List<LeaveStatus>>(
                Status.Succeeded,
                HttpStatusCode.OK,
                String.Empty, (await _leaveStatusRepository.GetAllAsync()).Select(x =>
                                            new LeaveStatus()
                                            {
                                                Uid = x.Uid,
                                                Name = x.Name,
                                                TenantId = x.TenantId
                                            }).ToList());
        }

        public async Task<Response<List<LeaveTimeSlot>>> GetLeaveTimeSlot()
        {
            return new Response<List<LeaveTimeSlot>>(
                Status.Succeeded,
                HttpStatusCode.OK,
                String.Empty, (await _leaveTimeSlotRepository.GetAllAsync()).Select(x =>
                                            new LeaveTimeSlot()
                                            {
                                                Uid = x.Uid,
                                                Name = x.Name,
                                                TenantId = x.TenantId
                                            }).ToList());
        }

        public async Task<Response<List<LeaveType>>> GetLeaveType()
        {
            return new Response<List<LeaveType>>(
                Status.Succeeded,
                HttpStatusCode.OK,
                String.Empty, (await _leaveTypeRepository.GetAllAsync()).Where(e => e.TenantId.Equals(_callerService.TenantId)).Select(x =>
                                            new LeaveType()
                                            {
                                                Uid = x.Uid,
                                                Name = x.Name,
                                                TenantId = x.TenantId,
                                                Code = x.Code,
                                                Count = x.Count,
                                                GenderId = x.GenderId,
                                                DurationId = x.DurationId,
                                                Occurrence = x.Occurrence
                                            }).ToList());
        }

    }
}