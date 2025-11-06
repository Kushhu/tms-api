// <copyright file="VmService.cs" company="Kwiqwork Tech Studio LLP">
// Copyright (c) 2024 All Rights Reserved
// </copyright>
// <author>Ruchit</author>
// <date>24-05-2024</date>
// <summary>Base tenant action controller class</summary>

using School.Core.Extention;
using School.Data.Constants;
using School.Data.Entities;
using School.Data.Filters;
using School.DB.Context;
using School.JWT;
using School.Repository;
using System.ComponentModel.DataAnnotations;
using System.Linq.Expressions;
using System.Reflection;

namespace School.Tenant.Service
{
    /// <summary>
    /// Generic service that contains CRUD implementation
    /// </summary>
    /// <typeparam name="T">Type of Entity</typeparam>
    /// <typeparam name="Tvm">Type of View Model</typeparam>
    /// <typeparam name="Tfilter">Type of Filter</typeparam>
    /// <typeparam name="TResult">Type of Result</typeparam>
    public abstract class VmService<T, Tvm, Tfilter, TResult> : Service<T, TenantContext>, IVmService<T, Tvm, Tfilter, TResult> where T : class where Tvm : class where Tfilter : class where TResult : class
    {
        #region 'Service Instance'
        /// <summary>
        /// Instance of the caller service
        /// </summary>
        protected readonly ICallerService _callerService;
        #endregion

        #region 'Constructor'
        /// <summary>
        /// Constructor of the service
        /// </summary>
        /// <param name="repository">Entity repository instance</param>
        /// <param name="callerService">Callser service instance</param>
        public VmService(
            IRepository<T, TenantContext> repository,
            ICallerService callerService)
            : base(repository)
        {
            _callerService = callerService;
        }
        #endregion

        #region 'Implementation'

        #region 'Get'
        /// <summary>
        /// Get list of the entity records
        /// </summary>
        /// <param name="filter">Filter class instance</param>
        /// <returns></returns>
        public abstract Task<TResult> GetListAsync(Tfilter filter);

        /// <summary>
        /// Get all the entity records
        /// </summary>
        /// <returns></returns>
        public abstract Task<IQueryable<T>> GetAll();

        /// <summary>
        /// Filter entity records by search
        /// </summary>
        /// <param name="query"></param>
        /// <param name="keyword"></param>
        /// <returns></returns>
        public abstract IQueryable<T> WhereContains(IQueryable<T> query, string keyword);

        /// <summary>
        /// Filter entity records by date filter
        /// </summary>
        /// <param name="query"></param>
        /// <param name="keyword"></param>
        /// <returns></returns>
        public virtual IQueryable<T> WhereDate(IQueryable<T> query, Tfilter filter)
        {
            return query;
        }

        /// <summary>
        /// Filter entity records
        /// </summary>
        /// <param name="query"></param>
        /// <param name="filter"></param>
        /// <returns></returns>
        public virtual IQueryable<T> WhereFilter(IQueryable<T> query, Tfilter filter)
        {
            return query;
        }

        /// <summary>
        /// Predicate for the get all records. By default TenantId, IsDelted and IsActive checked.
        /// </summary>
        /// <returns></returns>
        public virtual Expression<Func<T, bool>> Filter()
        {
            // Build predicate dynamically
            var parameter = Expression.Parameter(typeof(T), "x");

            // Create expressions for individual checks
            var tenantIdCheck = Expression.Equal(Expression.Property(parameter, Constant.Field.TenantId), Expression.Constant(_callerService.TenantId));
            var isDeletedCheck = Expression.Equal(Expression.Property(parameter, Constant.Field.IsDeleted), Expression.Constant(false));
            var isActiveCheck = Expression.Equal(Expression.Property(parameter, Constant.Field.IsActive), Expression.Constant(true));

            // Combine all conditions using AndAlso
            var combinedCondition = Expression.AndAlso(
                Expression.AndAlso(tenantIdCheck, isDeletedCheck),
                isActiveCheck);

            // Create lambda expression
            return Expression.Lambda<Func<T, bool>>(combinedCondition, parameter);
        }

        /// <summary>
        /// Get all the entity records by filter
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        public virtual async Task<IEnumerable<TResult>> GetAll(Tfilter filter)
        {
            return (await base.GetAllAsync((filter as Filter)!)).ToList().ToResult<T, TResult>();
        }

        /// <summary>
        /// Get entity record by Guid
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public virtual async Task<TResult> GetByUidAsync(Guid uid)
        {
            return (await base.GetAsync(uid)).ToResult<T, TResult>();
        }

        /// <summary>
        /// Get records count
        /// </summary>
        /// <returns></returns>
        public virtual async Task<int> GetCount()
        {
            return (await GetAll()).Count();
        }
        #endregion

        #region 'Add'
        /// <summary>
        /// Create new entity record
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public virtual async Task<TResult> AddAsync(Tvm model)
        {
            // Perform validation before save
            ValidateAdd(model);

            // Transform model into entity type
            T entity = ToEntity(model);

            // Perform any pre add operation
            await PreAddOperations(entity, model);

            // Add into db context without saving into db
            entity = await _repository.AddAsync(entity);

            // Perform any post add operation
            await PostAddOperations(entity, model);

            return ToEntityResult(entity);
        }

        /// <summary>
        /// Validate entity before create
        /// </summary>
        /// <param name="model"></param>
        public virtual void ValidateAdd(Tvm model)
        {
            model.ToValidate<Tvm>();
        }

        /// <summary>
        /// Set tenant and user id
        /// </summary>
        /// <param name="entity"></param>
        public virtual async Task SetTenant(T entity)
        {
            PropertyInfo propCreatedBy = typeof(T).GetProperty(Constant.Field.CreatedBy, BindingFlags.Public | BindingFlags.Instance)!;
            if (null != propCreatedBy && propCreatedBy.CanWrite)
            {
                propCreatedBy.SetValue(entity, _callerService.UserUid, null);
            }

            PropertyInfo propTenantId = typeof(T).GetProperty(Constant.Field.TenantId, BindingFlags.Public | BindingFlags.Instance)!;
            if (null != propTenantId && propTenantId.CanWrite)
            {
                propTenantId.SetValue(entity, _callerService.TenantId, null);
            }

            await Task.CompletedTask;
        }

        /// <summary>
        /// Convert view model into entity
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public virtual T ToEntity(Tvm model)
        {
            return model.ToEntity<T, Tvm>();
        }

        /// <summary>
        /// Convert entity to result 
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public virtual TResult ToEntityResult(T entity)
        {
            return entity.ToResult<T, TResult>();
        }
        #endregion

        #region 'Pre Add Event'
        /// <summary>
        /// Pre Add option trigger
        /// Override in the service in case there are some opentations 
        /// specific to the entity that needs to be override before add
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public virtual async Task PreAddOperations(T entity, Tvm model)
        {
            // Set tenant information in entity
            await SetTenant(entity);
        }
        #endregion

        #region 'Post Add Event'
        /// <summary>
        /// Post Add option trigger
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public virtual async Task PostAddOperations(T entity, Tvm model)
        {
            // Nothing to do as a generic post event
            // Override in the service in case there are some opentations 
            // specific to the entity that needs to be override after add

            await Task.FromResult(Task.CompletedTask);
        }
        #endregion

        #region 'Update'
        /// <summary>
        /// Update entity record
        /// </summary>
        /// <param name="model"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public virtual async Task<TResult> UpdateAsync(Tvm model, long id)
        {
            model.ToValidate<Tvm>();
            return (await base.UpdateAsync(model.ToEntity<T, Tvm>())).ToResult<T, TResult>();
        }

        /// <summary>
        /// Update entity record
        /// </summary>
        /// <param name="model"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ValidationException"></exception>
        public virtual async Task<TResult> UpdateAsync(Tvm model, Guid id)
        {
            if (id == Guid.Empty)
            {
                throw new ArgumentNullException(nameof(id));
            }

            // Perform validation before save
            ValidateUpdate(model);

            // Get record from db 
            T entity = await _repository.GetAsync(id) ?? throw new ValidationException(Message.NotFound);

            // Perform any pre update operation
            await PreUpdateOperations(entity, model);

            // Update entity in db
            entity = await _repository.UpdateAsync(model.ToEntity(entity), id);

            ArgumentNullException.ThrowIfNull(entity, nameof(T));

            // Perform any post add operation
            await PostUpdateOperations(entity, model);

            return ToEntityResult(entity);
        }

        /// <summary>
        /// Validate entity before update
        /// </summary>
        /// <param name="model"></param>
        public virtual void ValidateUpdate(Tvm model)
        {
            model.ToValidate<Tvm>();
        }

        #endregion

        #region 'Pre Update Event'
        /// <summary>
        /// Pre Update option trigger
        /// Override in the service in case there are some opentations 
        /// specific to the entity that needs to be override before update
        /// </summary>
        /// <param name="entity"></param>
        /// <param name="model"></param>
        /// <returns></returns>
        public virtual async Task PreUpdateOperations(T entity, Tvm model)
        {
            await VerifyTenantBeforeOperation(entity);

            // Set updated by data
            PropertyInfo updatedBy = entity.GetType().GetProperty(Constant.Field.UpdatedBy, BindingFlags.Public | BindingFlags.Instance)!;
            if (null != updatedBy && updatedBy.CanWrite)
            {
                updatedBy.SetValue(model, _callerService.UserUid, null);
            }

            await Task.FromResult(Task.CompletedTask);
        }
        #endregion

        #region 'Post Update Event'
        /// <summary>
        /// Post Update option trigger
        /// Override in the service in case there are some opentations 
        /// specific to the entity that needs to be override after update
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public virtual async Task PostUpdateOperations(T entity, Tvm model)
        {
            await Task.FromResult(Task.CompletedTask);
        }
        #endregion

        /// <summary>
        /// Get select options for the entity
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public virtual Task<IEnumerable<SelectOption>> GetSelectOptions()
        {
            throw new NotImplementedException();
        }
        #endregion


        /// <summary>
        /// Verify that the operation is being performed is authorized
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        public async Task VerifyTenantBeforeOperation(T entity)
        {
            // Check if the entity has the TenantId
            PropertyInfo tenantIdPi = entity.GetType().GetProperty(Constant.Field.TenantId, BindingFlags.Public | BindingFlags.Instance)!;
            object? tenantId = tenantIdPi.GetValue(entity, null);

            // If tenant id does not found then continue with operation
            if (tenantId == null)
            {
                await Task.CompletedTask;
            }

            // If tenant id found then check the entiy tenant id is matching with logged in tenant
            // If the tenant id does not match then unauthorize the request otherwise continue
            if (!_callerService.TenantId.Equals(tenantId))
            {
                throw new InvalidOperationException(Message.UnauthorizedOperation);
            }
        }

    }
}
