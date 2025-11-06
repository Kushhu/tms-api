// <copyright file="UserDetailResult.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>07-10-2024</date>
// <summary>User with etra fields</summary>

using School.Data.Entities;

namespace School.Data.Results
{
    public class UserDetailResult: User
    {
        public string? ProfileUrl { get; set; }
    }
}
