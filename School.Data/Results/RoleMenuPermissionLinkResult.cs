// <copyright file="RoleMenuPermissionLinkResult.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>14-10-2024</date>
// <summary>Role menu permission link result link external fields</summary>

using School.Data.Entities;

namespace School.Data.Results
{
    public class RoleMenuPermissionLinkResult 
    {
        public IEnumerable<RoleMenuPermissionLink>? RoleMenuPermissionLink { get; set; }
    }
}
