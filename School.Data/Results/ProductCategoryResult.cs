// <copyright file="ProductCategoryResult.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>25-10-2024</date>
// <summary>Set external fields - product count</summary>

using School.Data.Entities;

namespace School.Data.Results
{
    public class ProductCategoryResult : ProductCategory
    {
        public int? ProductCount { get; set; }

        public ProductCategoryResult(ProductCategory category, int count)
        {
            Name = category.Name;
            ProductCount = count;
            Code = category.Code;
            Uid = category.Uid;
            TenantId = category.TenantId;
            CreatedBy = category.CreatedBy;
            CreatedOn = category.CreatedOn;
            UpdatedBy = category.UpdatedBy;
            UpdatedOn = category.UpdatedOn;
            IsActive = category.IsActive;
            DeletedOn = category.DeletedOn;
           IsDeleted = category.IsDeleted;
        }
        
    }
}
