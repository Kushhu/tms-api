// <copyright file="SessionCardResult.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Kushagra</author>
// <date>25-11-2024</date>
// <summary>Session attendance result external fields</summary>

using School.Data.Entities;

namespace School.Data.Results
{
    public class SessionCardResult
    {
        public ClassSessionDayLink Session { get; set; }
        public Class Class { get; set; }
        public bool Attendance { get; set; }
        public Guid? ShiftId { get; set; }
        public Guid? SectionId { get; set; }
        public Guid? ClassShiftLinkId { get; set; }
        public Guid? EducationYearId { get; set; }
        public ProxyClassTeacher? ProxyClassTeacher { get; set; }
        public SessionCardResult(Class Class, ClassSessionDayLink Session, bool hasAttendances, Guid? shiftId, Guid? sectionId, Guid? classShiftLinkId, Guid? educationYearId)
        {
            this.Class = Class;
            this.Session = Session;
            this.Attendance = hasAttendances;
            ShiftId = shiftId;
            SectionId = sectionId;
            ClassShiftLinkId = classShiftLinkId;
            EducationYearId = educationYearId;
        }
    }
}