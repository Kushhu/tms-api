// <copyright file="Smtp.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>11-09-2024</date>
// <summary>Smtp class for email</summary>

namespace School.Data.Helpers
{
    public class Smtp
    {
        public string? HostName { get; set; }
        public string? Password { get; set; }
        public string? User { get; set; }
        public string? Port { get; set; }
    }
}
