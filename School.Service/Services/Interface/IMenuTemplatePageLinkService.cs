// <copyright file="IMenuTemplatePageLinkService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>06-03-2025</date>
// <summary>Interface for IMenuTemplatePageLinkService service</summary>

using School.Data.Entities;
using School.Data.Filters;
using School.Data.Responses;
using School.Data.Results;
using School.Data.ViewModels;

namespace School.Tenant.Service.Services.Interface
{
    public interface IMenuTemplatePageLinkService : IVmService<MenuTemplatePageLink, MenuTemplatePageLinkVm, MenuTemplateFilter, Result<MenuTemplatePageLinkResult>>
    {
        Task<Response<UserRoleMenuTemplatePageLinkResult>> GetUserRoleMenuTemplate();
    }
}
