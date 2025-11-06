// <copyright file="RoleMenuPermissionLinkService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Nirupa</author>
// <date>14-10-2024</date>
// <summary>Implementation of role menu permissions interface</summary>

using School.Core.Extention;
using School.Data.Constants;
using School.Data.Entities;
using School.Data.Filters;
using School.Data.Helpers;
using School.Data.Queries;
using School.Data.Responses;
using School.Data.Results;
using School.Data.ViewModels;
using School.DB.Context;
using School.JWT;
using School.Repository;
using School.Tenant.Service.Services.Interface;

namespace School.Tenant.Service.Services.Implementation
{
    /// <summary>
    /// Implementation of the role menu permission link interface
    /// </summary>
    public class RoleMenuPermissionLinkService : VmService<RoleMenuPermissionLink, RoleMenuPermissionsVm, Filter, Result<RoleMenuPermissionLinkResult>>, IRoleMenuPermissionLinkService
    {
        #region Property Init
        private readonly IMenuService _menuService;
        private readonly IMenuItemService _menuItemService;
        private readonly IMenuComponentService _menuComponentService;
        private readonly IMenuItemComponentLinkService _menuItemComponentLinkService;
        private readonly IRoleMenuComponentPermissionLinkService _roleMenuComponentPermissionLinkService;

        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the RoleMenuPermissionLinkService
        /// </summary>
        /// <param name="roleMenuPermissionLinkRepository"></param>
        /// <param name="callerService"></param>
        public RoleMenuPermissionLinkService(IRepository<RoleMenuPermissionLink, TenantContext> roleMenuPermissionLinkRepository, 
            ICallerService callerService, 
            IMenuService menuService, 
            IMenuItemService menuItemService,
            IMenuComponentService menuComponentService,
            IMenuItemComponentLinkService menuItemComponentLinkService,
            IRoleMenuComponentPermissionLinkService roleMenuComponentPermissionLinkService
            )
            : base(roleMenuPermissionLinkRepository, callerService)
        {
            _menuService = menuService;
            _menuItemService = menuItemService;
            _menuComponentService = menuComponentService;
            _menuItemComponentLinkService = menuItemComponentLinkService;
            _roleMenuComponentPermissionLinkService = roleMenuComponentPermissionLinkService;

        }
        #endregion

        #region 'Get'
        /// <summary>
        /// Get list of the role permission result
        /// </summary>
        /// <param name="filter">Object of the filter permissions result</param>
        /// <returns>List of the role permissions result matching filter</returns>
        public override async Task<Result<RoleMenuPermissionLinkResult>> GetListAsync(Filter filter)
        {
            IQueryable<RoleMenuPermissionLink> query = (await GetAll())
                                                .Filter<RoleMenuPermissionLink, Filter>(filter, WhereFilter)
                                                .Contains<RoleMenuPermissionLink>(filter, WhereContains)
                                                .Sort<RoleMenuPermissionLink>(filter);

            return new Result<RoleMenuPermissionLinkResult>(
                        entity: new RoleMenuPermissionLinkResult()
                        {
                            RoleMenuPermissionLink = []
                        });
        }

        /// <summary>
        /// Get RoleMenuPermissionLink
        /// </summary>
        /// <returns></returns>
        public override async Task<IQueryable<RoleMenuPermissionLink>> GetAll()
        {
            return await Task.Run(() =>
            {
                return Task.FromResult(_repository.DbContext.RoleMenuPermissionLink.Where(x => !x.IsDeleted && x.TenantId.Equals(_callerService.TenantId)));
            });
        }

        /// <summary>
        /// Filter RoleMenuPermissionLink
        /// </summary>
        /// <param name="query">IQueryable<RoleMenuPermissionLink></param>
        /// <param name="k">Search keyword</param>
        /// <returns></returns>
        public override IQueryable<RoleMenuPermissionLink> WhereContains(IQueryable<RoleMenuPermissionLink> query, string k)
        {
            return query.Where(x => (
                x.RoleId!.ToString().Contains(k)
            ));
        }

        /// <summary>
        /// Filter role menu permission result
        /// </summary>
        /// <param name="query">IQueryable<RoleMenuPermissionLink></param>
        /// <param name="filter">Search by id</param>
        /// <returns></returns>
        public override IQueryable<RoleMenuPermissionLink> WhereFilter(IQueryable<RoleMenuPermissionLink> query, Filter filter)
        {
            return query;
        }

        /// <summary>
        /// Get all menu sub menu and components with permissions
        /// </summary>
        /// <param name="query">IQueryable<RoleMenuPermissionLink></param>
        /// <param name="filter">Search by id</param>
        /// <returns></returns>
        public async Task<Response> GetPermissionByRole(Guid roleId)
        {
            List<RoleMenuPermissionLink> roleMenuPermissions = (await GetAllAsync()).Where(r => r.RoleId == roleId).ToList();
            List<RoleMenuComponentPermissionLink> roleMenuComponentPermissionLink = (await _roleMenuComponentPermissionLinkService.GetAllAsync()).Where(r => r.RoleId == roleId).ToList(); ;
            List<Menu> menus = (await _menuService.GetAllAsync()).ToList();
            List<MenuItem> menuItems = (await _menuItemService.GetAllAsync()).ToList();
            List<MenuComponent> menuComponents = await GetMenuComponents();
            List<MenuItemComponentLink> menuItemComponentLinks = await GetMenuItemComponentLinks();

            roleMenuPermissions = roleMenuPermissions.Where(rmp => menuItems.Any(mi => mi.Uid == rmp.MenuItemId)).ToList();

            List<MenuPermission> menuPermissions = roleMenuPermissions.Any()
                ? await BuildExistingMenuPermissions(roleMenuPermissions, roleMenuComponentPermissionLink, menus, menuItems, menuComponents, menuItemComponentLinks)
                : await SetNewMenuPermissionList(menus, menuItems);

            RoleMenuPermissionResult result = new RoleMenuPermissionResult
            {
                RoleId = roleId,
                Entity = menuPermissions
            };

            return new Response(Status.Succeeded, System.Net.HttpStatusCode.OK, result);
        }
        #endregion

        #region 'Post'
        /// <summary>
        /// Add bulk data into role menu permissions and role menu component permission table
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public override async Task<Result<RoleMenuPermissionLinkResult>> AddAsync(RoleMenuPermissionsVm model)
        {
            ValidateAdd(model);
            RoleMenuPermissionLink entity = ToEntity(model);
            await PreAddOperations(entity, model);
            await RoleMenuPermissionServices(model);
            await _repository.SaveAsync();
            return ToEntityResult(entity);
        }
        #endregion

        #region 'Private Functions'
        /// <summary>
        /// Add permissions result services
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task RoleMenuPermissionServices(RoleMenuPermissionsVm model)
        {
            if (model.Menus == null || !model.Menus.Any())
            {
                await Task.CompletedTask;
                return;
            }
            await RoleMenuPermissionsLinkToBeAdded(model);
            await RoleMenuPermissionsLinkToBeUpdated(model);
            await AddRoleMenuItemCompoent(model);
            _repository.DbContext.SaveChanges();
        }

        /// <summary>
        /// Add new permissions into table
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task RoleMenuPermissionsLinkToBeAdded(RoleMenuPermissionsVm model)
        {
            List<RoleMenuPermissionLink> rolePermissions = ToRoleMenuPermissionLinks(model);
            var newServicesToBeAdded = rolePermissions.Where(x => Guid.Empty.Equals(x.Uid));
            _repository.DbContext.RoleMenuPermissionLink.AddRange(newServicesToBeAdded!);
            await Task.CompletedTask;
        }

        /// <summary>
        /// Update existing permissions
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task RoleMenuPermissionsLinkToBeUpdated(RoleMenuPermissionsVm model)
        {
            List<RoleMenuPermissionLink> rolePermissions = ToRoleMenuPermissionLinks(model);
            var existingServicesToBeUpdated = rolePermissions.Where(x => !Guid.Empty.Equals(x.Uid));
            RoleMenuPermissionLink roleMenuPermissionLink;

            foreach (var item in existingServicesToBeUpdated)
            {
                roleMenuPermissionLink = (await _repository.DbContext.RoleMenuPermissionLink.FindAsync(item.Uid))!;
                if (roleMenuPermissionLink != null)
                {
                    var (updatedEntity, isChanged) = item.CheckChanges(roleMenuPermissionLink);

                    if (item.IsDeleted)
                    {
                        roleMenuPermissionLink.IsDeleted = true;
                        roleMenuPermissionLink.DeletedOn = Utility.GetCurrentDateTime();
                        isChanged = true;
                    }
                    if (isChanged)
                    {
                        roleMenuPermissionLink.UpdatedBy = _callerService.UserUid;
                        _repository.DbContext.RoleMenuPermissionLink.Update(updatedEntity);
                    }
                }
            }
        }

        /// <summary>
        /// Return permissions result to permissions result link result
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public override Result<RoleMenuPermissionLinkResult> ToEntityResult(RoleMenuPermissionLink entity)
        {
            IQueryable<RoleMenuPermissionLink>? roleMenuPermissionLink = _repository.DbContext.RoleMenuPermissionLink
                   .AsQueryable()
                   .Where(a => a.RoleId == entity.RoleId);

            RoleMenuPermissionLinkResult roleMenuPermissionLinkResult = new()
            {
                RoleMenuPermissionLink = roleMenuPermissionLink.ToList(),
            };

            return new Result<RoleMenuPermissionLinkResult>(roleMenuPermissionLinkResult);
        }

        /// <summary>
        /// Return role menu permisssions link data
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public List<RoleMenuPermissionLink> ToRoleMenuPermissionLinks(RoleMenuPermissionsVm roleMenuPermissionsVm)
        {
            return roleMenuPermissionsVm.Menus
                .SelectMany(menuPermission => menuPermission.MenuItems
                    .Select(menuItemPermission => new RoleMenuPermissionLink
                    {
                        Uid = menuItemPermission.Uid,
                        RoleId = roleMenuPermissionsVm.RoleId,
                        MenuId = menuPermission.MenuId,
                        MenuItemId = menuItemPermission.MenuItemId,
                        IsFull = menuItemPermission.IsFull,
                        IsView = menuItemPermission.IsView,
                        IsAdd = menuItemPermission.IsAdd,
                        IsEdit = menuItemPermission.IsEdit,
                        IsDelete = menuItemPermission.IsDelete,
                        TenantId = _callerService.TenantId,
                        CreatedBy = _callerService.UserUid
                    }))
                .ToList();
        }

        /// <summary>
        /// Add role menu component data after adding role menu item permissions
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        private async Task AddRoleMenuItemCompoent(RoleMenuPermissionsVm model)
        {
            List<RoleMenuComponentPermissionLink> roleMenuItemComPermissions = ToRoleMenuItemComponentLinks(model);
            if (roleMenuItemComPermissions.Count > 0)
            {
                RoleMenuComponentPermissionLinkVm componentVm = new RoleMenuComponentPermissionLinkVm
                {
                    RoleMenuComponentPermissionLink = roleMenuItemComPermissions
                };
            await _roleMenuComponentPermissionLinkService.AddAsync(componentVm);
            }
        }

        /// <summary>
        /// return role menu item component data from vm
        /// </summary>
        /// <param name="roleMenuPermissionsVm"></param>
        /// <returns></returns>
        public List<RoleMenuComponentPermissionLink> ToRoleMenuItemComponentLinks(RoleMenuPermissionsVm roleMenuPermissionsVm)
        {
            return roleMenuPermissionsVm.Menus
                .SelectMany(menuPermission => menuPermission.MenuItems
                    .SelectMany(menuItemPermission => menuItemPermission.Components
                        .Select(component => new RoleMenuComponentPermissionLink
                        {
                            Uid = component.Uid,
                            RoleId = roleMenuPermissionsVm.RoleId,
                            MenuComponentId = component.ComponentId,
                            IsFull = component.IsFull,
                            IsView = component.IsView,
                            IsAdd = component.IsAdd,
                            IsEdit = component.IsEdit,
                            IsDelete = component.IsDelete,
                            TenantId = _callerService.TenantId,
                            CreatedBy = _callerService.UserUid
                        })))
                .ToList();
        }

        /// <summary>
        /// return master menu component data
        /// </summary>
        /// <returns></returns>
        private async Task<List<MenuComponent>> GetMenuComponents()
        {
            return (await _menuComponentService.GetAllAsync()).ToList();
        }

        /// <summary>
        /// return menu item component with permissions
        /// </summary>
        /// <returns></returns>
        private async Task<List<MenuItemComponentLink>> GetMenuItemComponentLinks()
        {
            return (await _menuItemComponentLinkService.GetAllAsync()).ToList();
        }

        /// <summary>
        /// return existing menu permissions
        /// </summary>
        /// <param name="roleMenuPermissions"></param>
        /// <param name="roleMenuComponentPermissionLink"></param>
        /// <param name="menus"></param>
        /// <param name="menuItems"></param>
        /// <param name="menuComponents"></param>
        /// <param name="menuItemComponentLinks"></param>
        /// <returns></returns>
        private async Task<List<MenuPermission>> BuildExistingMenuPermissions(
            List<RoleMenuPermissionLink> roleMenuPermissions,
            List<RoleMenuComponentPermissionLink> roleMenuComponentPermissionLink,
            List<Menu> menus,
            List<Data.Entities.MenuItem> menuItems,
            List<MenuComponent> menuComponents,
            List<MenuItemComponentLink> menuItemComponentLinks)
        {
            List<MenuPermission> menuPermissions = roleMenuPermissions.GroupBy(p => p.MenuId).Select(g =>
            {
                Menu? menu = menus.FirstOrDefault(m => m.Uid == g.Key);
                List<MenuItemPermission> menuItemResult = BuildMenuItemPermissions(g, menuItems, roleMenuComponentPermissionLink, menuComponents, menuItemComponentLinks);
                bool isFull = menuItemResult.All(mi => mi.IsFull);

                return new MenuPermission
                {
                    MenuId = g.Key,
                    MenuName = menu?.Name ?? string.Empty,
                    IsFull = isFull,
                    MenuItems = menuItemResult
                };
            }).ToList();

            await AddMissingMenus(menus, menuItems, roleMenuComponentPermissionLink, menuComponents, menuItemComponentLinks, menuPermissions);

            return menuPermissions;
        }

        /// <summary>
        /// return menu item permissions
        /// </summary>
        /// <param name="menuPermissionGroup"></param>
        /// <param name="roleMenuComponentPermissionLink"></param>
        /// <param name="menuItems"></param>
        /// <param name="menuComponents"></param>
        /// <param name="menuItemComponentLinks"></param>
        /// <returns></returns>
        private List<MenuItemPermission> BuildMenuItemPermissions(
            IGrouping<Guid, RoleMenuPermissionLink> menuPermissionGroup,
            List<Data.Entities.MenuItem> menuItems,
            List<RoleMenuComponentPermissionLink> roleMenuComponentPermissionLink,
            List<MenuComponent> menuComponents,
            List<MenuItemComponentLink> menuItemComponentLinks)
        {
            return menuPermissionGroup.Select(menuPermission =>
            {
                MenuItem? menuItem = menuItems.FirstOrDefault(mi => mi.Uid == menuPermission.MenuItemId);
                List<MenuItemComponentPermission> components = BuildMenuItemComponentPermissions(menuPermission.MenuItemId, menuItemComponentLinks, menuComponents, roleMenuComponentPermissionLink);

                return new MenuItemPermission
                {
                    Uid = menuPermission.Uid,
                    MenuItemId = menuPermission.MenuItemId,
                    MenuItemName = menuItem?.Name ?? string.Empty,
                    IsFull = menuPermission.IsFull,
                    IsView = menuPermission.IsView,
                    IsAdd = menuPermission.IsAdd,
                    IsEdit = menuPermission.IsEdit,
                    IsDelete = menuPermission.IsDelete,
                    Components = components
                };
            }).ToList();
        }

        /// <summary>
        /// return menu item component permissions
        /// </summary>
        /// <param name="menuItemId"></param>
        /// <param name="roleMenuComponentPermissionLink"></param>
        /// <param name="menuComponents"></param>
        /// <param name="menuItemComponentLinks"></param>
        /// <returns></returns>
        private List<MenuItemComponentPermission> BuildMenuItemComponentPermissions(
            Guid menuItemId,
            List<MenuItemComponentLink> menuItemComponentLinks,
            List<MenuComponent> menuComponents,
            List<RoleMenuComponentPermissionLink> roleMenuComponentPermissionLink)
        {
            return menuItemComponentLinks
                .Where(link => link.MenuItemId == menuItemId)
                .Select(link =>
                {
                    MenuComponent? component = menuComponents.FirstOrDefault(c => c.Uid == link.MenuComponentId);
                    return BuildMenuItemComponentPermission(component, roleMenuComponentPermissionLink);
                }).ToList();
        }

        /// <summary>
        /// return menu item component permission
        /// </summary>
        /// <param name="component"></param>
        /// <param name="roleMenuComponentPermissionLink"></param>
        /// <returns></returns>
        private MenuItemComponentPermission BuildMenuItemComponentPermission(
            MenuComponent component,
            List<RoleMenuComponentPermissionLink> roleMenuComponentPermissionLink)
        {
            RoleMenuComponentPermissionLink? roleComponentPermission = roleMenuComponentPermissionLink
                .FirstOrDefault(rcp => rcp.MenuComponentId == component?.Uid);

            return new MenuItemComponentPermission
            {
                Uid = roleComponentPermission?.Uid ?? Guid.Empty,
                ComponentId = component?.Uid ?? Guid.Empty,
                ComponentName = component?.Name ?? string.Empty,
                IsFull = roleComponentPermission?.IsFull ?? false,
                IsView = roleComponentPermission?.IsView ?? false,
                IsAdd = roleComponentPermission?.IsAdd ?? false,
                IsEdit = roleComponentPermission?.IsEdit ?? false,
                IsDelete = roleComponentPermission?.IsDelete ?? false
            };
        }

        /// <summary>
        /// Add missiong menu if new menu added in menu master but not in permissions table 
        /// </summary>
        /// <param name="menuItems"></param>
        /// <param name="roleMenuComponentPermissionLink"></param>
        /// <param name="menuComponents"></param>
        /// <param name="menuItemComponentLinks"></param>
        /// <param name="existingMenuPermissions"></param>
        /// <returns></returns>
        private async Task AddMissingMenus(
            List<Menu> menus,
            List<Data.Entities.MenuItem> menuItems,
            List<RoleMenuComponentPermissionLink> roleMenuComponentPermissionLink,
            List<MenuComponent> menuComponents,
            List<MenuItemComponentLink> menuItemComponentLinks,
            List<MenuPermission> existingMenuPermissions)
        {
            foreach (var menu in menus)
            {
                if (!existingMenuPermissions.Any(mp => mp.MenuId == menu.Uid))
                {
                    MenuPermission? newMenuPermission = await CreateNewMenuPermission(menu, menuItems, roleMenuComponentPermissionLink, menuComponents, menuItemComponentLinks);
                    existingMenuPermissions.Add(newMenuPermission);
                }
            }
        }

        /// <summary>
        /// Create new menu permission for new menu 
        /// </summary>
        /// <param name="menuItems"></param>
        /// <param name="roleMenuComponentPermissionLink"></param>
        /// <param name="menuComponents"></param>
        /// <param name="menuItemComponentLinks"></param>
        /// <returns></returns>
        private async Task<MenuPermission> CreateNewMenuPermission(
            Menu menu,
            List<Data.Entities.MenuItem> menuItems,
            List<RoleMenuComponentPermissionLink> roleMenuComponentPermissionLink,
            List<MenuComponent> menuComponents,
            List<MenuItemComponentLink> menuItemComponentLinks)
        {
            MenuPermission newMenuPermission = new MenuPermission
            {
                MenuId = menu.Uid,
                MenuName = menu.Name,
                IsFull = false,
                IsView = false,
                IsAdd = false,
                IsEdit = false,
                IsDelete = false,
                MenuItems = menuItems
                    .Where(mi => mi.MenuId == menu.Uid)
                    .Select(mi => BuildNewMenuItemPermission(mi, roleMenuComponentPermissionLink, menuComponents, menuItemComponentLinks))
                    .ToList()
            };

            return newMenuPermission;
        }

        /// <summary>
        /// Create new menu item permission for new menu 
        /// </summary>
        /// <param name="menuItem"></param>
        /// <param name="roleMenuComponentPermissionLink"></param>
        /// <param name="menuComponents"></param>
        /// <param name="menuItemComponentLinks"></param>
        /// <returns></returns>
        private MenuItemPermission BuildNewMenuItemPermission(
            Data.Entities.MenuItem menuItem,
            List<RoleMenuComponentPermissionLink> roleMenuComponentPermissionLink,
            List<MenuComponent> menuComponents,
            List<MenuItemComponentLink> menuItemComponentLinks)
        {
            List<MenuItemComponentPermission> components = BuildMenuItemComponentPermissions(menuItem.Uid, menuItemComponentLinks, menuComponents, roleMenuComponentPermissionLink);

            return new MenuItemPermission
            {
                Uid = Guid.Empty,
                MenuItemId = menuItem.Uid,
                MenuItemName = menuItem.Name,
                IsFull = false,
                IsView = false,
                IsAdd = false,
                IsEdit = false,
                IsDelete = false,
                Components = components
            };
        }

        /// <summary>
        /// Create new menu permission list 
        /// </summary>
        /// <param name="menus"></param>
        /// <param name="menuItems"></param>
        /// <returns></returns>
        public async Task<List<MenuPermission>> SetNewMenuPermissionList(List<Menu> menus, List<Data.Entities.MenuItem> menuItems)
        {
            List<MenuComponent> menuComponents = await GetMenuComponents();
            List<MenuItemComponentLink> menuItemComponentLinks = await GetMenuItemComponentLinks();
            
            return menus.Select(menu => new MenuPermission
            {
                MenuId = menu.Uid,
                MenuName = menu.Name,
                IsFull = false,
                IsView = false,
                IsAdd = false,
                IsEdit = false,
                IsDelete = false,
                MenuItems = menuItems
                    .Where(mi => mi.MenuId == menu.Uid)
                    .Select(mi => BuildNewMenuItemPermission(mi, new List<RoleMenuComponentPermissionLink>(), menuComponents, menuItemComponentLinks))
                    .ToList()
            }).ToList();
        }

        #endregion
    }
}
