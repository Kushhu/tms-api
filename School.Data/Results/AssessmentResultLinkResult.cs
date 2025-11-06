// <copyright file="AssessmentResulyAddedResult.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>08-08-2024</date>
// <summary>Assessment result link external fields</summary>

using School.Data.Entities;

namespace School.Data.Results
{
    public class AssessmentResultLinkResult : ActiveCreateDeleteUpdate
    {
        public string? Name { get; set; }
        public List<AssessmentResultLink>? Result { get; set; }

        public AssessmentResultLinkResult(Assessment item)
        {
            Name = item.Name;
            Uid = item.Uid;
            TenantId = item.TenantId;
            IsActive = item.IsActive;
            CreatedBy = item.CreatedBy;
            CreatedOn = item.CreatedOn;
            UpdatedBy = item.UpdatedBy;
            UpdatedOn = item.UpdatedOn;
            IsDeleted = item.IsDeleted;
            DeletedOn = item.DeletedOn;
        }
    }
}
