// <copyright file="MenuTemplatePageLinkService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>06-03-2025</date>
// <summary>Implementation of menu template link operation</summary>

using Microsoft.EntityFrameworkCore;
using School.Core.Extention;
using School.Data.Constants;
using School.Data.Entities;
using School.Data.Enums;
using School.Data.Filters;
using School.Data.Helpers;
using School.Data.Responses;
using School.Data.Results;
using School.Data.ViewModels;
using School.DB.Context;
using School.JWT;
using School.Repository;
using School.Tenant.Service.Services.Interface;
using System.ComponentModel.DataAnnotations;
using System.Net;

namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation of the menu template page Service
    /// </summary>
    public class MenuTemplatePageLinkService : VmService<MenuTemplatePageLink, MenuTemplatePageLinkVm, MenuTemplateFilter, Result<MenuTemplatePageLinkResult>>, IMenuTemplatePageLinkService
    {
        #region 'Declaration'
        private readonly IMenuTemplateActionPermissionService _menuTemplateActionPermissionService;
        private readonly IMenuTemplateComponentPermissionService _menuTemplateComponentPermissionService;
        private readonly IMenuTemplatesService _menuTemplatesService;
        private readonly IRoleService _roleService;
        private readonly ISchoolService _schoolService;
        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the MenuTemplatePageLinkService
        /// </summary>
        /// <param name="menuTemplatePageLinkRepository"></param>
        /// <param name="callerService"></param>
        public MenuTemplatePageLinkService(IRepository<MenuTemplatePageLink, TenantContext> menuTemplatePageLinkRepository, ICallerService callerService, 
                IMenuTemplateActionPermissionService menuTemplateActionPermissionService, 
                IMenuTemplateComponentPermissionService menuTemplateComponentPermissionService,
                IMenuTemplatesService menuTemplatesService, IRoleService roleService, ISchoolService schoolService)
            : base(menuTemplatePageLinkRepository, callerService)
        {
            _menuTemplateActionPermissionService = menuTemplateActionPermissionService;
            _menuTemplateComponentPermissionService = menuTemplateComponentPermissionService;
            _menuTemplatesService = menuTemplatesService;
            _roleService = roleService;
            _schoolService = schoolService;
        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the menu template pagr Link 
        /// </summary>
        /// <param name="filter">Object of the filter menu template page link filter</param>
        /// <returns>List of the menu template page link matching filter</returns>
        public override async Task<Result<MenuTemplatePageLinkResult>> GetListAsync(MenuTemplateFilter filter)
        {
            Guid templateId = filter.TemplateId ?? Guid.Empty;

            MenuTemplatePageLinkResult result = await CreateMenuTemplatePageLinkResult(templateId);

            return new Result<MenuTemplatePageLinkResult>(
                        result);
        }

        /// <summary>
        /// Get menu template page Link
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<MenuTemplatePageLink>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.MenuTemplatePageLink.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter menu template page Link
        /// </summary>
        /// <param name="query">IQueryable<Medium></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<MenuTemplatePageLink> WhereContains(IQueryable<MenuTemplatePageLink> query, string k)
        {
            return query.Where(x => (
                x.MenuTemplateId!.ToString().Contains(k)
            ));
        }

        /// <summary>
        /// Filter menu template page Link
        /// </summary>
        /// <param name="query">IQueryable<MenuTemplatePageLink></param>
        /// <param name="filter">Search by id</param>
        /// <returns></returns>
        public override IQueryable<MenuTemplatePageLink> WhereFilter(IQueryable<MenuTemplatePageLink> query, MenuTemplateFilter filter)
        {
            query = query.Where(cs => cs.PageId.Equals(filter.TemplateId));
            return query;
        }

        /// <summary>
        /// Get menu template that's been creared to its role
        /// </summary>
        /// <returns>Returns menuTemplate of his role</returns>
        public async Task<Response<UserRoleMenuTemplatePageLinkResult>> GetUserRoleMenuTemplate()
        {
            var (menuTemplate, roleId) = await GetUserSchoolMenuTemplate();

            var (allPageLinks, actionPermissions, componentPermissions) = await GetMenuTemplateData(menuTemplate.Uid, roleId);

            List<MenuTemplateCategory> menuCategories = GetTemplateCategoriesAsync(allPageLinks, actionPermissions, componentPermissions);

            UserRoleMenuTemplatePageLinkResult result = new()
            {
                Menu = menuCategories
            };

            return new Response<UserRoleMenuTemplatePageLinkResult>(true, HttpStatusCode.OK, result);
        }
        #endregion

        #region 'Add'
        /// <summary>
        /// Add bulk data into menu template page Link
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task<Result<MenuTemplatePageLinkResult>> AddAsync(MenuTemplatePageLinkVm model)
        {
            ValidateAdd(model);
            MenuTemplatePageLink entity = ToEntity(model);
            await PreAddOperations(entity, model);
            await MenuTemplatePageLinkServices(model);
            await _repository.SaveAsync();
            entity.MenuTemplateId = model!.MenuTemplateId;
            return ToEntityResult(entity);
        }
        #endregion

        #region 'Private Functions'
        /// <summary>
        /// Add menu template page Link services to add or update data
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task MenuTemplatePageLinkServices(MenuTemplatePageLinkVm model)
        {
            await MenuTemplatePageLinkToBeAdded(model);
            await MenuTemplatePageLinkToBeUpdated(model);
            await MenuTemplateActionPermissionToBeAdded(model);
            await MenuTemplateComponentPermissionToBeAdded(model);
             _repository.DbContext.SaveChanges();
        }

        /// <summary>
        /// Add menu template page Link 
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task MenuTemplatePageLinkToBeAdded(MenuTemplatePageLinkVm model)
        {
            if (model.MenuTemplatePageLinkAdd == null || !model.MenuTemplatePageLinkAdd.Any())
            {
                await Task.CompletedTask;
                return;
            }
            
            _repository.DbContext.MenuTemplatePageLink.AddRange(model.MenuTemplatePageLinkAdd!.Select(x => ToPageActionLinkService(x)));
            await Task.CompletedTask;
        }

        /// <summary>
        /// Add menu template action permission
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns> 
        private async Task MenuTemplateActionPermissionToBeAdded(MenuTemplatePageLinkVm model)
        {
            var menuTemplateActionPermissions = model.MenuTemplatePageLinkAdd?
                .Concat(model.MenuTemplatePageLinkEdit ?? [])
                .SelectMany(vm => vm.MenuTemplateActionPermission)
                .ToList() ?? [];

            if (menuTemplateActionPermissions.Any())
            {
                var menuTemplateActionPermissionVm = new MenuTemplateActionPermissionVm
                {
                    MenuTemplateActionPermission = menuTemplateActionPermissions
                };

                await _menuTemplateActionPermissionService.AddAsync(menuTemplateActionPermissionVm);
            }
        }

        /// <summary>
        /// Add menu template component permission  
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>       
        private async Task MenuTemplateComponentPermissionToBeAdded(MenuTemplatePageLinkVm model)
        {
            var menuTemplateComponentPermissions = model.MenuTemplatePageLinkAdd?
                .Concat(model.MenuTemplatePageLinkEdit ?? [])
                .SelectMany(vm => vm.MenuTemplateComponentPermission)
                .ToList() ?? [];

            if (menuTemplateComponentPermissions.Any())
            {
                var menuTemplateComponentPermissionVm = new MenuTemplateComponentPermissionVm
                {
                    MenuTemplateComponentPermission = menuTemplateComponentPermissions
                };

                await _menuTemplateComponentPermissionService.AddAsync(menuTemplateComponentPermissionVm);
            }
        }
        /// <summary>
        /// Update existing menu template page Link
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task MenuTemplatePageLinkToBeUpdated(MenuTemplatePageLinkVm model)
        {
            if (model.MenuTemplatePageLinkEdit == null || !model.MenuTemplatePageLinkEdit.Any())
            {
                await Task.CompletedTask;
                return;
            }
            var existingServicesToBeUpdated = model.MenuTemplatePageLinkEdit!.Where(x => !Guid.Empty.Equals(x.Uid));
            MenuTemplatePageLink menuTemplatePageLink;

            foreach (var item in existingServicesToBeUpdated)
            {
                menuTemplatePageLink = (await _repository.DbContext.MenuTemplatePageLink.FindAsync(item.Uid))!;
                if (menuTemplatePageLink != null)
                {
                    var (updatedEntity, isChanged) = item.CheckChanges(menuTemplatePageLink);

                    if (item.IsDeleted)
                    {
                        menuTemplatePageLink.IsDeleted = true;
                        menuTemplatePageLink.DeletedOn = Utility.GetCurrentDateTime();
                        isChanged = true;
                    }
                    if (isChanged)
                    {
                        menuTemplatePageLink.UpdatedBy = _callerService.UserUid;
                        _repository.DbContext.MenuTemplatePageLink.Update(updatedEntity);
                    }

                }
            }
        }

        /// <summary>
        /// Get MenuTemplatePageLink object
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="x"></param>
        /// <returns></returns>
        private MenuTemplatePageLink ToPageActionLinkService(MenuTemplatePageLink x)
        {
            return new MenuTemplatePageLink()
            {
                PageId = x.PageId,
                MenuTemplateId = x.MenuTemplateId,
                ParentId = x.ParentId,
                Category = x.Category,
                Label = x.Label,
                IsDefault = x.IsDefault,
                Sort = x.Sort,
                TranslationKey = x.TranslationKey,
                Icon = x.Icon,
                Uid = x.Uid,
                CreatedBy = _callerService.UserUid,
                CreatedOn = x.CreatedOn,
                UpdatedBy = _callerService.UserUid,
                UpdatedOn = x.UpdatedOn,
                IsDeleted = x.IsDeleted,
                TenantId = _callerService.TenantId,
                IsActive = true
            };
        }

        /// <summary>
        /// Return menu template page link to menu template page link result
        /// </summary>
        /// <param name="entity"></param>
        /// <returns>MenuTemplatePageLinkResult with list of menu template page links and template detail </returns>
        public override Result<MenuTemplatePageLinkResult> ToEntityResult(MenuTemplatePageLink entity)
        {         
            MenuTemplatePageLinkResult menuTemplatePAgeLinkResult = CreateMenuTemplatePageLinkResult(entity.MenuTemplateId).GetAwaiter().GetResult();
            return new Result<MenuTemplatePageLinkResult>(menuTemplatePAgeLinkResult);
        }

        /// <summary>
        /// Return menu template page link to menu template result
        /// </summary>
        /// <param name="uid">Unique identifier of the menu template page link</param>
        /// <returns>MenuTemplatePageLinkResult with list of menu template page links and template detail </returns>
        public override async Task<Result<MenuTemplatePageLinkResult>> GetByUidAsync(Guid uid)
        {
            MenuTemplatePageLink? menuTemplatePageLink = await _repository.DbContext.MenuTemplatePageLink
                .Where(c => !c.IsDeleted && c.TenantId.Equals(_callerService.TenantId) && c.Uid.Equals(uid))
                .FirstOrDefaultAsync();
            if (menuTemplatePageLink == null)
            {
                throw new ValidationException(Message.PageNotFound);
            }
           
            MenuTemplatePageLinkResult menuTemplatePAgeLinkResult = await CreateMenuTemplatePageLinkResult(menuTemplatePageLink.MenuTemplateId);  
            return new Result<MenuTemplatePageLinkResult>(menuTemplatePAgeLinkResult);
        }

        /// <summary>
        /// Return a MenuTemplatePageLink object containing menu template detail and menu template page link data
        /// </summary>
        /// <param name="templateId">Unique identifier of the menu template</param>
        /// <returns>Returns an instance of MenuTemplatePageLinkResult contain template detail and template page link data</returns>
        public async Task<MenuTemplatePageLinkResult> CreateMenuTemplatePageLinkResult(Guid templateId)
        {
            MenuTemplates menuTemplate = (await _menuTemplatesService.GetAllAsync()).Where(m => !m.IsDeleted && m.Uid.Equals(templateId)).FirstOrDefault()!;

            var (pageLinks, actionPermissions, componentPermissions) = await GetMenuTemplateData(menuTemplate.Uid);

            List<MenuTemplatePageLinkWithPermissionResult> pageLinkResults = pageLinks.Select(pagelink => new MenuTemplatePageLinkWithPermissionResult(pagelink)
            {
                MenuTemplateActionPermission = actionPermissions.GetValueOrDefault(pagelink.Uid) ?? [],
                MenuTemplateComponentPermission = componentPermissions.GetValueOrDefault(pagelink.Uid) ?? []
            }).ToList();

            return new MenuTemplatePageLinkResult(menuTemplate)
            {
                MenuTemplatePageLink = pageLinkResults
            };
        }
        #endregion

        #region Private Functions
        /// <summary>
        /// Get menu template catgories
        /// </summary>
        /// <param name="menuTemplatePageLinks"></param>
        /// <param name="actionPermissions"></param>
        /// <param name="componentPermissions"></param>
        /// <returns></returns>
        private List<MenuTemplateCategory> GetTemplateCategoriesAsync(List<MenuTemplatePageLink> menuTemplatePageLinks, 
                                                                      Dictionary<Guid, List<MenuTemplateActionPermission>> actionPermissions, 
                                                                      Dictionary<Guid, List<MenuTemplateComponentPermission>> componentPermissions)
        {
            List<MenuTemplatePageLink> parentPageLinks = menuTemplatePageLinks
                .Where(m => m.ParentId == null)
                .OrderBy(m => m.Sort)
                .ToList();

            return parentPageLinks.Select(parent => BuildMenuCategory(parent, menuTemplatePageLinks, actionPermissions, componentPermissions))
                     .ToList();
        }

        /// <summary>
        /// Builds a single menu category from a parent page link and its associated data
        /// </summary>
        /// <param name="parent">Parent menu template page link</param>
        /// <param name="allLinks">Complete list of menu template page links</param>
        /// <param name="actionPermissions">Dictionary of action permissions by page link UID</param>
        /// <param name="componentPermissions">Dictionary of component permissions by page link UID</param>
        /// <returns>A configured menu template category</returns>
        private MenuTemplateCategory BuildMenuCategory(MenuTemplatePageLink parent, 
                                                      List<MenuTemplatePageLink> allLinks, 
                                                      Dictionary<Guid, List<MenuTemplateActionPermission>> actionPermissions,
                                                      Dictionary<Guid, List<MenuTemplateComponentPermission>> componentPermissions)
        {
            List<MenuTemplatePageLink> childLinks = allLinks
                .Where(m => m.ParentId.Equals(parent.Uid))
                .OrderBy(m => m.Sort)
                .ToList();

            bool hasChildren = childLinks.Any();

            return new MenuTemplateCategory(parent)
            {
                Pages = hasChildren
                    ? childLinks.Select(link => new MenuTemplatePageLinkWithPermissionResult(link)
                    {
                        MenuTemplateActionPermission = actionPermissions.GetValueOrDefault(link.Uid, []),
                        MenuTemplateComponentPermission = componentPermissions.GetValueOrDefault(link.Uid, [])
                    }).ToList()
                    : [],
                ActionPermissions = hasChildren ? [] : actionPermissions.GetValueOrDefault(parent.Uid, []),
                ComponentPermissions = hasChildren ? [] : componentPermissions.GetValueOrDefault(parent.Uid, [])
            };
        }

        /// <summary>
        /// Get all necessary data for menuTemplate
        /// </summary>
        /// <param name="menuTemplateId"></param>
        /// <returns></returns>
        private async Task<(List<MenuTemplatePageLink>, Dictionary<Guid, List<MenuTemplateActionPermission>>, Dictionary<Guid, List<MenuTemplateComponentPermission>>)> GetMenuTemplateData(Guid menuTemplateId, Guid? roleId = null)
        {
            var pageLinksTask = Task.FromResult(_repository.DbContext.MenuTemplatePageLink.Where(a => !a.IsDeleted && a.MenuTemplateId.Equals(menuTemplateId)).ToList());
            var actionPermissionsTask = _menuTemplateActionPermissionService.GetAllAsync();
            var componentPermissionsTask = _menuTemplateComponentPermissionService.GetAllAsync();

            await Task.WhenAll(pageLinksTask, actionPermissionsTask, componentPermissionsTask);

            List<MenuTemplatePageLink> pageLinks = pageLinksTask.Result;

            HashSet<Guid> pageLinkIds = pageLinks.Select(p => p.Uid).ToHashSet();

            bool isKwiqwork = _callerService.Role.Equals(nameof(Roles.Kwiq));

            /// Get actionPermission and componentPermission into Dictionary for faster data find
            Dictionary<Guid, List<MenuTemplateActionPermission>> actionPermissions = actionPermissionsTask.Result.Where(m => !m.IsDeleted && pageLinkIds.Contains(m.MenuTemplatePageLinkId) 
                                                                                                                                          && (isKwiqwork || (!isKwiqwork && roleId.HasValue && m.RoleId.Equals(roleId))))
                                                                                                                                         .GroupBy(m => m.MenuTemplatePageLinkId)
                                                                                                                                         .ToDictionary(g => g.Key, g => g.ToList());

            Dictionary<Guid, List<MenuTemplateComponentPermission>> componentPermissions = componentPermissionsTask.Result.Where(m => !m.IsDeleted && pageLinkIds.Contains(m.MenuTemplatePageLinkId)
                                                                                                                                          && (isKwiqwork || (!isKwiqwork && roleId.HasValue && m.RoleId.Equals(roleId))))
                                                                                                                                         .GroupBy(m => m.MenuTemplatePageLinkId)
                                                                                                                                         .ToDictionary(g => g.Key, g => g.ToList());

            return (pageLinks, actionPermissions, componentPermissions);
        }

        /// <summary>
        /// Get menuTemplate for user
        /// </summary>
        /// <param name="menuTemplates"></param>
        /// <param name="school"></param>
        /// <returns></returns>
        private async Task<(MenuTemplates, Guid)> GetUserSchoolMenuTemplate()
        {
            var (schools, roles, menuTemplates) = await FetchUserDataAsync();

            School.Data.Entities.School school = schools.FirstOrDefault(s => !s.IsDeleted && s.Uid == _callerService.TenantId)
                ?? throw new InvalidOperationException(Message.SchoolNotFound);

            Role role = roles.FirstOrDefault(r => !r.IsDeleted && r.Code == _callerService.InfoCode)
                ?? throw new InvalidOperationException(Message.UserRoleNotFound);

            MenuTemplates menuTemplate = ResolveMenuTemplate(school, menuTemplates);
            return (menuTemplate, role.Uid);
        }

        /// <summary>
        /// Resolves the appropriate menu template for a given school
        /// </summary>
        /// <param name="school">The school entity to resolve the template for</param>
        /// <param name="menuTemplates">List of available menu templates</param>
        /// <returns>The resolved menu template</returns>
        private MenuTemplates ResolveMenuTemplate(School.Data.Entities.School school, List<MenuTemplates> menuTemplates)
        {
            if (school.MenuTemplateId.Equals(Guid.Empty))
            {
                return menuTemplates.FirstOrDefault(m => !m.IsDeleted && m.IsDefault)
                    ?? throw new InvalidOperationException(Message.NoDefaultMenuTemplate);
            }

            MenuTemplates? template = menuTemplates.FirstOrDefault(m => !m.IsDeleted && m.Uid.Equals(school.MenuTemplateId));

            return template ?? menuTemplates.FirstOrDefault(m => !m.IsDeleted && m.IsDefault)
                ?? throw new InvalidOperationException(Message.MenuTemplateNotFound);
        }

        /// <summary>
        /// Fetches user-related data including schools, roles, and menu templates asynchronously
        /// </summary>
        /// <returns>A tuple containing lists of schools, roles, and menu templates</returns>
        private async Task<(List<School.Data.Entities.School> Schools, List<Role> Roles, List<MenuTemplates> MenuTemplates)> FetchUserDataAsync()
        {
            var schoolTask = _schoolService.GetAllAsync();
            var roleTask = _roleService.GetAllAsync();
            var menuTemplateTask = _menuTemplatesService.GetAllAsync();

            await Task.WhenAll(schoolTask, roleTask, menuTemplateTask);

            return (schoolTask.Result.ToList(), roleTask.Result.ToList(), menuTemplateTask.Result.ToList());
        }

        /// <summary>
        /// Get list of menuTemplatePageLinks by template id
        /// </summary>
        /// <param name="templateId"></param>
        /// <returns>Returns list of menuTemplatePageLink templateId</returns>
        private async Task<List<MenuTemplatePageLink>> GetMenuTemplatePageLinkByTemplateId(Guid templateId)
        {
            List<MenuTemplatePageLink>? menuTemplatePageLink = _repository.DbContext.MenuTemplatePageLink
               .Where(a => !a.IsDeleted && a.TenantId.Equals(_callerService.TenantId) && a.MenuTemplateId.Equals(templateId))
               .ToList();

            return menuTemplatePageLink;
        }

        /// <summary>
        /// Create and return list of MenuTemplatePageLinkWithPermission result
        /// </summary>
        /// <param name="menuTemplatePageLink"></param>
        /// <returns>List of MenuTemplatePageLinkWithPermission result</returns>
        private async Task<List<MenuTemplatePageLinkWithPermissionResult>> GetMenuTemplatePageLinkResult(List<MenuTemplatePageLink>? menuTemplatePageLink)
        {
            List<MenuTemplatePageLinkWithPermissionResult> menuTemplatePageLinkWithPermissionResults = [];
            foreach (var pagelink in menuTemplatePageLink)
            {
                MenuTemplatePageLinkWithPermissionResult menuTemplatePageLinkWithPermissionResult = new(pagelink)
                {
                    MenuTemplateActionPermission = await GetLinkedActionPermisssionsByPageLinkId(pagelink.Uid),
                    MenuTemplateComponentPermission = await GetLinkedComponentPermisssionsByPageLinkId(pagelink.Uid)
                };

                menuTemplatePageLinkWithPermissionResults.Add(menuTemplatePageLinkWithPermissionResult);
            }

            return menuTemplatePageLinkWithPermissionResults;
        }

        /// <summary>
        /// Get all linked actions permissions of pageLink
        /// </summary>
        /// <param name="pageLinkId"></param>
        /// <returns>Linked action permissions of perticular pageLink</returns>
        private async Task<List<MenuTemplateActionPermission>> GetLinkedActionPermisssionsByPageLinkId(Guid pageLinkId)
        {
            List<MenuTemplateActionPermission> menuTemplateActionPermissions = (await _menuTemplateActionPermissionService.GetAllAsync()).Where(m => !m.IsDeleted
                                                                                                                                                    && m.TenantId.Equals(_callerService.TenantId)
                                                                                                                                                    && m.MenuTemplatePageLinkId.Equals(pageLinkId)).ToList();
            return menuTemplateActionPermissions ?? [];
        }

        /// <summary>
        /// Get all linked components permissions of pageLink
        /// </summary>
        /// <param name="pageLinkId"></param>
        /// <returns>Linked component permissions of perticular pageLink</returns>
        private async Task<List<MenuTemplateComponentPermission>> GetLinkedComponentPermisssionsByPageLinkId(Guid pageLinkId)
        {
            List<MenuTemplateComponentPermission> menuTemplateComponentPermissions = (await _menuTemplateComponentPermissionService.GetAllAsync()).Where(m => !m.IsDeleted
                                                                                                                                                    && m.TenantId.Equals(_callerService.TenantId)
                                                                                                                                                    && m.MenuTemplatePageLinkId.Equals(pageLinkId)).ToList();
            return menuTemplateComponentPermissions ?? [];
        }
        #endregion
    }
}
