// <copyright file="ClassShiftVm.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>05-02-2025</date>
// <summary>Represents a record of student attendace result.</summary>

using School.Data.Entities;

namespace School.Data.Results
{
    public class StudentFaceDetactionResult 
    {
        public string? Name { get; set; }
        public Guid InfoId { get; set; }
        public string? InfoCode { get; set; }
        public string? Class {  get; set; }
        public string? Phone {  get; set; }
        public DateTime TimeStamp { get; set; }
        public bool Out { get; set; }
        public dynamic? RecognitionResult { get; set; }

        public StudentFaceDetactionResult(StudentAttendance attendance, UserBasicData studentBasicData, string name)
        {
            Name = name;
            InfoId = attendance.InfoId;
            InfoCode = attendance.InfoCode;
            Class = studentBasicData.ClassName;
            Phone = studentBasicData.Phone;
            TimeStamp = attendance.TimeStamp;
            Out = attendance.Punch;
        }
        public StudentFaceDetactionResult() { }
    }

    public class UserBasicData
    {
        public string? Phone { get; set; }
        public string? ClassName { get; set; }

        public UserBasicData(string phone, string className)
        {
            Phone = phone;
            ClassName = className;
        }
        public UserBasicData() { }
    }
}
