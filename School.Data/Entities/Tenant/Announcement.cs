// <copyright file="Announcement.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Kushagra</author>
// <date>17-09-2024</date>
// <summary>Represents a Announcement record.</summary>

using Microsoft.AspNetCore.Http;
using School.Data.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace School.Data.Entities
{

    public class Announcement : ActiveCreateDeleteUpdate
    {
        [Required]
        public string? Title { get; set; }

        [Required]
        public string? Description { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [Required]
        public AnnouncementRecipient RecipientType { get; set; }

        public Guid? ClassId { get; set; }

        public string? ImageUrl { get; set; }
        
        [NotMapped]
        public IFormFile? Image { get; set; }
    }
}
