// <copyright file="LeaveApplicationForHrResult.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>19-09-2024</date>
// <summary>Leave application result for hr</summary>

using Microsoft.AspNetCore.Http;
using School.Data.Entities;

namespace School.Data.Results
{
    public class LeaveApplicationForHrResult
    {
        public Guid Uid { get; set; }
        public string? EmployeeName { get; set; }
        public Guid LeaveTypeId { get; set; }
        public string? LeaveName { get; set; }
        public string? Reason { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal Days { get; set; }
        public Guid StatusId { get; set; }
        public string? StatusName { get; set; }
        public DateTime? AppliedOn { get; set; }
        public string? ProofUrl { get; set; }
        public IFormFile? Proof { get; set; }
        public List<LeaveApplicationLink>? LeaveApplicationLink { get; set; }
        public string? StatusCode { get; set; }

    }
}
