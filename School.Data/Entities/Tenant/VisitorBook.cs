// <copyright file="VisitorBook.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Hiren</author>
// <date>17-12-2024</date>
// <summary>Represents a VisitorBook class.</summary>


using System.ComponentModel.DataAnnotations;

namespace School.Data.Entities
{
    public class VisitorBook : ActiveCreateDeleteUpdate
    {
        [Required]
        public string? FirstName { get; set; } 

        public string? MiddleName { get; set; }

        [Required]
        public string? LastName { get; set; } 
       
        [Required]
        public string? Purpose { get; set; }
         
        public string? ContactNumber {  get; set; }
        
        [Required]
        public DateTime Date { get; set; }
 
        [Required]
        public string? InTime { get; set; }
        
        public string? OutTime { get; set; }

        public string? ToMeet  { get; set; }

        public string? PreviousSchool { get; set; }
        
        public string? Email { get; set; }

    }
}
