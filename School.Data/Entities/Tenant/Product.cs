// <copyright file="Product.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Prerak</author>
// <date>14-10-2024</date>
// <summary>Represents Product Entity.</summary>

using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class Product : ActiveCreateDeleteUpdate
    {

        [Required, Length(1, 50), StringLength(50)]
        public string? Name { get; set; }

        [Required, Length(1, 100), StringLength(100)]
        public string? Description { get; set; }

        [Required, Length(1, 50), StringLength(50)]
        public string? SerialNumber { get; set; }

        public Guid ProductCategoryId{ get; set; }

        public Guid BrandId{ get; set; }
        public Guid EmployeeId{ get; set; }

        [Required, Length(1, 10),]
        public string? Status { get; set; }

        public DateTime PurchaseDate { get; set; }

        public decimal Health { get; set; }

        public decimal PurchaseCost { get; set; }

        [Required, Length(1, 50), StringLength(50)]
        public string? Model { get; set; }

        public string? Notes { get; set; }


    }
}
