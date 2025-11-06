// <copyright file="ClassFeeStructure.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>10-06-2024</date>
// <summary>Represents a class structure of class fee structure.</summary>

namespace School.Data.Entities
{
    public class ClassFeeStructure : ActiveCreateDeleteUpdate
    {
        public Guid ClassId { get; set; }

        public string? FeeComponentId { get; set; }

        public decimal Amount { get; set; }

        public Guid ClassFeeId { get; set; }

        public ClassFeeStructure Clone()
        {
            return new ClassFeeStructure
            {
                Uid = this.Uid,
                CreatedBy = this.CreatedBy,
                CreatedOn = this.CreatedOn,
                UpdatedOn = this.UpdatedOn,
                UpdatedBy = this.UpdatedBy,
                IsDeleted = this.IsDeleted,
                DeletedOn = this.DeletedOn,
                IsActive = this.IsActive,
                TenantId = this.TenantId,
                FeeComponentId = this.FeeComponentId,
                ClassId = this.ClassId,
                Amount = this.Amount,
                ClassFeeId = this.ClassFeeId
            };
        }
    }
}
