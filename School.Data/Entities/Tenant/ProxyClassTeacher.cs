// <copyright file="ProxyTeacherClass.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2025 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>07-04-2025</date>
// <summary>Represents an proxy class teacher.</summary>

namespace School.Data.Entities
{
    public class ProxyClassTeacher : ActiveCreateDeleteUpdate
    {
        public Guid ClassSessionDaylinkId { get; set; }
        public DateTime ProxyDate { get; set; }
        public Guid TeacherId { get; set; }
        public Guid SubjectId { get; set; }
    }
}
