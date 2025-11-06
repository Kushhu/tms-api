// <copyright file="StudentFeeService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>13-06-2024</date>
// <summary>Implementation of student fee operation</summary>

using Microsoft.AspNetCore.Mvc;
using School.Data.Constants;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Queries;
using School.Data.Responses;
using School.Data.Results;
using School.DB.Context;
using School.JWT;
using School.Repository;
using School.Tenant.Service.Services.Interface;
using System.ComponentModel.DataAnnotations;

namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation of the Student Fee Service
    /// </summary>
    public class StudentFeeService : VmService<StudentFee, StudentFee, Filter, Result<StudentFeeResult>>, IStudentFeeService
    {
        #region 'Declaration'
        private readonly IStudentService _studentService;
        private readonly IClassService _classService;
        private readonly IFeeModeService _feeModeService;
        private readonly IFeeTypeService _feeTypeService;
        private readonly IClassFeeService _classFeeService;
        private readonly IClassFeeStructureService _classFeestructureService;
        private readonly ISchoolService _schoolService;
        private readonly IPdfGeneratorService _pdfGeneratorService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the StudentFeeService
        /// </summary>
        /// <param name="studentFeeRepository"></param>
        /// <param name="callerService"></param>
        public StudentFeeService(
            IRepository<StudentFee, TenantContext> studentFeeRepository,
            ICallerService callerService,
            IStudentService studentService,
            IClassService classService,
            IClassFeeService classFeeService,
            IClassFeeStructureService classFeestructureService,
            IFeeModeService feeModeService,
            IFeeTypeService feeTypeService,
            ISchoolService schoolService,
            IPdfGeneratorService pdfGeneratorService
            )
            : base(studentFeeRepository, callerService)
        {
            _studentService = studentService;
            _classService = classService;
            _classFeeService = classFeeService;
            _classFeestructureService = classFeestructureService;
            _feeModeService = feeModeService;
            _feeTypeService = feeTypeService;
            _schoolService = schoolService;
            _pdfGeneratorService = pdfGeneratorService;
        }
        #endregion

        #region Mobile use
        public async Task<Response> GetDashboardFees(ClassFilter filter)
        {
            if (!filter.ClassId.HasValue || !filter.EducationYearId.HasValue || !filter.ClassShiftLinkId.HasValue || !filter.StudentId.HasValue)
            {
                return new Response(true, System.Net.HttpStatusCode.OK, Message.FilterNotNull);
            }

            var studentPaidFees = from studentFee in await GetAll()
                                  where !filter.ClassId.HasValue || studentFee.ClassId == filter.ClassId.Value
                                  where !filter.EducationYearId.HasValue || studentFee.EducationYearId == filter.EducationYearId.Value
                                  where !filter.ClassShiftLinkId.HasValue || studentFee.ClassShiftLinkId == filter.ClassShiftLinkId.Value
                                  where !filter.StudentId.HasValue || studentFee.StudentId == filter.StudentId.Value
                                  select studentFee;

            IQueryable<ClassFee> classFees = (await _classFeeService.GetAllAsync()).AsQueryable();
            IQueryable<ClassFeeStructure> feeStructures = (await _classFeestructureService.GetAllAsync()).AsQueryable();

            var fees = from classFee in classFees
                       where !filter.ClassId.HasValue || classFee.ClassId == filter.ClassId.Value
                       where !filter.EducationYearId.HasValue || classFee.EducationYearId == filter.EducationYearId.Value
                       where !filter.ClassShiftLinkId.HasValue || classFee.ClassShiftLinkId == filter.ClassShiftLinkId.Value
                       join fee in feeStructures on classFee.Uid equals fee.ClassFeeId
                       where fee.IsActive
                       select fee;

            if (!studentPaidFees.Any())
            {
                return new Response(true, System.Net.HttpStatusCode.OK, Message.NoClassStudentAvl);
            }

            if (fees == null || !fees.Any())
            {
                return new Response(true, System.Net.HttpStatusCode.OK, Message.NoClassFeeAvl);
            }

            var result = new
            {
                ClassFees = fees.Sum(f => f.Amount),
                StudentPaidFees = studentPaidFees.Sum(f => f.Amount),
                LastPaidDate = studentPaidFees.OrderByDescending(f => f.FeeDate).FirstOrDefault()?.FeeDate
            };

            return new Response(true, System.Net.HttpStatusCode.OK, result);
        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the student fee
        /// </summary>
        /// <param name="filter">Object of the filter class</param>
        /// <returns>List of the student fee matching filter</returns>
        public override async Task<Result<StudentFeeResult>> GetListAsync(Filter filter)
        {
            IQueryable<StudentFee> query = (await GetAll())
                                                .Contains<StudentFee>(filter, WhereContains)
                                                .Sort<StudentFee>(filter);

            int totalCount = query.Count();
            query = query.Paging<StudentFee>(filter);

            IQueryable<Student> queryStudent = (await _studentService.GetAllAsync()).AsQueryable();
            IQueryable<Class> queryClass = (await _classService.GetAllAsync()).AsQueryable();
            IQueryable<FeeMode> queryFeeMode = (await _feeModeService.GetAllAsync()).AsQueryable();
            IQueryable<FeeType> queryFeeType = (await _feeTypeService.GetAllAsync()).AsQueryable();

            var result = (from item in query
                          join s in queryStudent on item.StudentId equals s.Uid
                          join c in queryClass on item.ClassId equals c.Uid
                          join m in queryFeeMode on item.FeeModeCode equals m.Code
                          join t in queryFeeType on item.FeeTypeCode equals t.Code
                          select new StudentFeeResult(item, s, c, m, t));

            return new Result<StudentFeeResult>(
                totalCount: totalCount,
                pageSize: filter.PageSize,
                pageNum: filter.Page,
                results: result);
        }

        /// <summary>
        /// Get Student Fee
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<StudentFee>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.StudentFee.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter Student Fee
        /// </summary>
        /// <param name="query">IQueryable<StudentFee></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<StudentFee> WhereContains(IQueryable<StudentFee> query, string k)
        {
            return query.Where(x => (
                x.FeeModeCode!.Contains(k) ||
                x.ReceiverName!.Contains(k) ||
                x.Comment!.Contains(k) ||
                x.TransactionId!.Contains(k) ||
                x.PaymentId!.Contains(k)
            ));
        }

        public override Result<StudentFeeResult> ToEntityResult(StudentFee entity)
        {
            Student? student = _repository.DbContext.Student
                .Where(x => x.Uid.Equals(entity.StudentId)).FirstOrDefault();

            Class? classData = _repository.DbContext.Class.FirstOrDefault(x => x.Uid.Equals(entity.ClassId))!;
            FeeMode? feeMode = _repository.DbContext.FeeMode.FirstOrDefault(x => x.Code!.Equals(entity.FeeModeCode))!;
            FeeType? feeType = _repository.DbContext.FeeType.FirstOrDefault(x => x.Code!.Equals(entity.FeeTypeCode))!;

            StudentFeeResult studentFeeResult = new(entity, student!, classData, feeMode, feeType);

            return new Result<StudentFeeResult>(studentFeeResult);
        }

        /// <summary>
        /// Return student fee to student fee result
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public override async Task<Result<StudentFeeResult>> GetByUidAsync(Guid uid)
        {
            StudentFee? studentFee = _repository.DbContext.StudentFee.Where(c => c.Uid.Equals(uid)).FirstOrDefault();
            if (studentFee == null)
            {
                throw new ValidationException(Message.NoStudentfeeAvl);
            }

            Student? student = await _studentService.GetAsync(studentFee.StudentId);
            Class? classData = await _classService.GetAsync(studentFee.ClassId);
            FeeMode? feeMode = _repository.DbContext.FeeMode.Where(d => d.Code == studentFee.FeeModeCode).FirstOrDefault()!;
            FeeType? feeType = _repository.DbContext.FeeType.Where(d => d.Code == studentFee.FeeTypeCode).FirstOrDefault()!;

            StudentFeeResult studentFeeResult = new StudentFeeResult(studentFee, student, classData, feeMode, feeType);           
            return new Result<StudentFeeResult>(studentFeeResult);
        }

        /// <summary>
        /// Get student fee data using student fee id
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public async Task<IActionResult> StudentFeePdf(Guid uid)
        {
            StudentFeeResult? studentFeeResult = (await GetByUidAsync(uid))?.Entity;
            Data.Entities.School? school = (await _schoolService.GetByUidAsync(_callerService.TenantId))?.Entity;
            string schoolName = school != null ? school.Name ?? string.Empty : string.Empty;

            if (studentFeeResult == null)
            {
                throw new ValidationException(Message.NoStudentfeeAvl);
            }
            var pdfBytes = _pdfGeneratorService.GeneratePdf(studentFeeResult, schoolName);

            return new FileContentResult(pdfBytes, Pdf.ContentType)
            {
                FileDownloadName = Pdf.FeeReceipt
            };
        }
        #endregion
    }
}
