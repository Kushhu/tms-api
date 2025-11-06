using Microsoft.AspNetCore.Mvc;
using School.API.Filters;
using School.Data.Constants;
using School.Data.Filters;
using School.Data.Responses;
using School.DB.Context;
using School.JWT;
using School.Tenant.Services;
using System.Reflection;

namespace School.API.Controllers
{
    /// <summary>
    /// Base Controller
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class BaseController<T> : BaseActionController where T : class
    {
        #region 'Initialization'
        /// <summary>
        /// Tenant Service Instance
        /// </summary>
        protected readonly IService<T, TenantContext> _service;

        /// <summary>
        /// Caller Service Instance
        /// </summary>
        protected readonly ICallerService _callerService;
        #endregion

        #region 'Constructor'
        /// <summary>
        /// Contructor of the Base Controller
        /// </summary>
        /// <param name="service"></param>
        /// <param name="callerService"></param>
        public BaseController(IService<T, TenantContext> service, ICallerService callerService)
        {
            _service = service;
            _callerService = callerService;
        }
        #endregion

        #region 'CRUD Api'
        /// <summary>
        /// Get all records
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [ValidateModelState]
        public virtual async Task<Response<IEnumerable<T>>> GetAll()
        {
            return Succeeded(await _service.GetAllAsync());
        }

        /// <summary>
        /// Get all records
        /// </summary>
        /// <returns></returns>
        [HttpGet("filtered")]
        [ValidateModelState]
        public virtual async Task<Response<List<T>>> GetAll([FromQuery] int page, [FromQuery] int pageSize, [FromQuery] string query)
        {
            var filter = new Filter()
            {
                Page = page,
                PageSize = pageSize,
                Query = query == "undefined" ? string.Empty : query,
            };
            return Succeeded((await _service.GetAllAsync(filter)).ToList());
        }

        /// <summary>
        /// Get record by id
        /// </summary>
        /// <param name="id">Id</param>
        /// <returns></returns>
        [HttpGet("{id}")]
        [ValidateModelState]
        public virtual async Task<Response<T>> Get(long id)
        {
            return Succeeded(await _service.GetAsync(id));
        }

        /// <summary>
        /// Get record by Guid
        /// </summary>
        /// <returns></returns>
        [HttpGet("uid/{uid}")]
        [ValidateModelState]
        public virtual async Task<Response<T>?> GetByUid(string uid)
        {
            if (Guid.TryParse(uid, out Guid Uid))
            {
                return Succeeded(await _service.GetAsync(Uid));
            }

            return null;
        }

        /// <summary>
        /// Create new record
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [ValidateModelState]
        public virtual async Task<Response<T>> Create([FromBody] T model)
        {
            PropertyInfo propCreatedBy = typeof(T).GetProperty(Constant.Field.CreatedBy, BindingFlags.Public | BindingFlags.Instance)!;
            if (propCreatedBy != null && propCreatedBy.CanWrite)
                propCreatedBy.SetValue(model, _callerService.UserUid, null);

            return Succeeded(await _service.AddAsync(model), Message.AddSuccess);
        }

        /// <summary>
        /// Update item by id
        /// </summary>
        /// <param name="model">Record to update</param>
        /// <param name="id">Id</param>
        /// <returns></returns>
        [HttpPut("{id}")]
        [ValidateModelState]
        public virtual async Task<Response<T>> Update([FromBody] T model, long id)
        {
            var entity = await _service.GetAsync(id);
            if (entity == null)
                return NotFound<T>(Message.UpdateError);

            PropertyInfo propUpdatedBy = typeof(T).GetProperty(Constant.Field.UpdatedBy, BindingFlags.Public | BindingFlags.Instance)!;
            if (propUpdatedBy != null && propUpdatedBy.CanWrite)
                propUpdatedBy.SetValue(model, _callerService.UserUid, null);

            return Succeeded(await _service.UpdateAsync(model, id), Message.UpdateSuccess);
        }

        /// <summary>
        /// Delete record by Id
        /// </summary>
        /// <param name="id">Id</param>
        /// <returns></returns>
        [HttpDelete("{id}")]
        [ValidateModelState]
        public virtual async Task<Response<T>> Delete(long id)
        {
            if (id <= 0)
                throw new ArgumentNullException(nameof(id));

            var entity = await _service.GetAsync(id);
            if (entity == null)
                return NotFound<T>(Message.DeleteError);

            await _service.DeleteAsync(entity, id);

            return Succeeded<T>(Message.DeleteSuccess);
        }
        #endregion
    }
}
