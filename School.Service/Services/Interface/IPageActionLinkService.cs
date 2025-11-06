// <copyright file="IPageActionLinkService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>06-03-2025</date>
// <summary>Interface for IPageActionLinkService service</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Results;
using School.Data.ViewModels;

namespace School.Tenant.Service.Services.Interface
{
    public interface IPageActionLinkService : IVmService<PageActionLink, PageActionLinkVm, PageFilter, Result<PageActionLinkResult>>
    {
    }
}
