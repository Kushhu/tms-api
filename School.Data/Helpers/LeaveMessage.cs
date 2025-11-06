// <copyright file="LeaveMessage.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>11-09-2024</date>
// <summary>LeaveMessage class for message</summary>

namespace School.Data.Helpers
{
    public class LeaveMessage
    {
        public string? Path { get; set; }
        public string? Subject { get; set; }
        public bool IsSendEmployee { get; set; }
        public string? LeaveType { get; set; }
        public string? Reason { get; set; }
        public string? UserName { get; set; }
        public string? Content { get; set; }
    }
}
