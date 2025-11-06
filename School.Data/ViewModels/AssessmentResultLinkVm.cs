// <copyright file="AssessmentResultLinkVm.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>08-08-2024</date>
// <summary>Assessment result link external fields</summary>

using School.Data.Entities;

namespace School.Data.ViewModels
{
    public class AssessmentResultLinkVm
    {
        public Guid AssessmentId { get; set; }
        public IEnumerable<AssessmentResultLink>? Result { get; set; }
    }
}
