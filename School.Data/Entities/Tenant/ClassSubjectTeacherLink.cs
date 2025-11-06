// <copyright file="ClassSubjectTeacherLink.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>10-06-2024</date>
// <summary>Represents a record of class subject teacher links.</summary>

namespace School.Data.Entities
{
    public class ClassSubjectTeacherLink : ActiveCreateDeleteUpdate
    {

        public Guid SubjectId { get; set; }

        public Guid TeacherId { get; set; }
        public Guid ClassSubjectId { get; set; }
    }
}
