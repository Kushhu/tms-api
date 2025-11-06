// <copyright file="MailConfig.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>11-09-2024</date>
// <summary>MailConfig class for email</summary>

namespace School.Send.Helper
{
    public class MailConfig
    {
        public string? HostName { get; set; }
        public string? Password { get; set; }
        public string? User { get; set; }
        public string? Port { get; set; }
    }
}
