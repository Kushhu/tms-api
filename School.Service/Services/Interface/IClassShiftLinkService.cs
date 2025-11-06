// <copyright file="IClassShiftLinkService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>27-07-2024</date>
// <summary>Interface for class shift link controller</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.Data.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace School.Tenant.Service.Services.Interface
{
    public interface IClassShiftLinkService : IVmService<ClassShiftLink, ClassShiftLink, Filter, Result<ClassShiftLink>>
    {
    }
}
