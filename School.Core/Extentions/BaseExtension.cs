using School.Data.Constants;
using System.Reflection;

namespace School.Core.Extention
{
    /// <summary>
    /// Base service extention
    /// </summary>
    public static class BaseExtension
    {
        #region 'Validation'
        /// <summary>
        /// Validate that class object is not null
        /// </summary>
        /// <typeparam name="Tvm">ViewModel class type</typeparam>
        /// <param name="model">ViewModel class instance</param>
        /// <exception cref="ArgumentException"></exception>
        public static void ToValidate<Tvm>(this Tvm model)
        {
            ArgumentNullException.ThrowIfNull(model, nameof(Tvm));
        }
        #endregion

        #region 'Entity'
        /// <summary>
        /// Convert the VM class instance into Entity class instance
        /// </summary>
        /// <typeparam name="T">Entity Type</typeparam>
        /// <typeparam name="Tvm">ViewModel Type</typeparam>
        /// <param name="model">ViewModel class instance</param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public static T ToEntity<T, Tvm>(this Tvm model)
        {
            ArgumentNullException.ThrowIfNull(model, nameof(Tvm));

            T entity = (T)Activator.CreateInstance(typeof(T))!;

            PropertyInfo[] sourceProperties = model.GetType().GetProperties();
            PropertyInfo[] destinationProperties = typeof(T).GetProperties()!;
            string[] restrictedColumns = GetRestrictedColumnsForAddOrUpdate();

            foreach (PropertyInfo pi in destinationProperties)
            {
                PropertyInfo sourcePi = sourceProperties.FirstOrDefault(x => x.Name == pi.Name && !restrictedColumns.Contains(pi.Name))!;
                if (sourcePi != null && sourcePi.PropertyType == pi.PropertyType)
                {
                    pi.SetValue(entity, sourcePi.GetValue(model));
                }
            }

            return entity;
        }

        /// <summary>
        /// Convert the VM class instance into Entity class instance
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <typeparam name="Tvm"></typeparam>
        /// <param name="model"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        public static T ToEntity<T, Tvm>(this Tvm model, T entity)
        {
            ArgumentNullException.ThrowIfNull(model, nameof(Tvm));

            PropertyInfo[] sourceProperties = model.GetType().GetProperties();
            PropertyInfo[] destinationProperties = entity?.GetType().GetProperties()!;
            string[] restrictedColumns = GetRestrictedColumnsForAddOrUpdate();

            foreach (PropertyInfo pi in destinationProperties)
            {
                PropertyInfo sourcePi = sourceProperties.FirstOrDefault(x => x.Name == pi.Name && !restrictedColumns.Contains(pi.Name))!;
                if (sourcePi != null && sourcePi.PropertyType == pi.PropertyType)
                {
                    pi.SetValue(entity, sourcePi.GetValue(model));
                }
            }

            return entity;
        }
        #endregion

        #region 'Copy'
        /// <summary>
        /// Copy source entity properties into target entity
        /// </summary>
        /// <typeparam name="T">Type of the source property</typeparam>
        /// <typeparam name="TTarget">Type of the target property</typeparam>
        /// <param name="entity">Instance of the source property</param>
        /// <returns>Instance of the Target type</returns>
        public static TTarget Copy<T, TTarget>(this T entity)
        {
            ArgumentNullException.ThrowIfNull(entity, nameof(T));

            TTarget target = (TTarget)Activator.CreateInstance(typeof(TTarget))!;
            PropertyInfo[] sourceProperties = entity.GetType().GetProperties();
            PropertyInfo[] targetProperties = target.GetType().GetProperties();
            string[] restrictedColumns = GetRestrictedColumnsForAddOrUpdate();

            foreach (PropertyInfo pi in targetProperties)
            {
                PropertyInfo sourcePi = sourceProperties.FirstOrDefault(x => x.Name == pi.Name && !restrictedColumns.Contains(pi.Name))!;
                if (sourcePi != null && sourcePi.PropertyType == pi.PropertyType)
                {
                    pi.SetValue(target, sourcePi.GetValue(entity, null), null);
                }
            }

            return target;
        }
        #endregion

        #region 'Result'
        /// <summary>
        /// Convert the Entity class instance into Result class instance
        /// </summary>
        /// <typeparam name="T">Entity Type</typeparam>
        /// <typeparam name="TResult">Result Type</typeparam>
        /// <param name="entity">Entity class instance</param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public static TResult ToResult<T, TResult>(this T entity)
        {
            ArgumentNullException.ThrowIfNull(entity, nameof(T));

            TResult result = (TResult)Activator.CreateInstance(typeof(TResult), entity)!;
            PropertyInfo[] sourceProperties = entity.GetType().GetProperties();
            PropertyInfo[] destinationProperties = result.GetType().GetProperties();

            foreach (PropertyInfo pi in destinationProperties)
            {
                PropertyInfo sourcePi = sourceProperties.FirstOrDefault(x => x.Name == pi.Name)!;
                if (sourcePi != null) pi.SetValue(result, sourcePi.GetValue(entity, null), null);
            }

            return result;
        }

        /// <summary>
        /// Convert the Entity class instance into Result class instance
        /// </summary>
        /// <typeparam name="T">Entity Type</typeparam>
        /// <typeparam name="TResult">Result Type</typeparam>
        /// <param name="entities">List of entities class instances</param>
        /// <returns></returns>
        public static List<TResult> ToResult<T, TResult>(this List<T> entities)
        {
            List<TResult> result = (List<TResult>)Activator.CreateInstance(typeof(List<TResult>))!;
            foreach (var item in entities)
            {
                result.Add(item.ToResult<T, TResult>());
            }

            return result;
        }
        #endregion

        #region 'Private Functions'
        /// <summary>
        /// Get restricted columns that will not be modified for the add or update operations
        /// </summary>
        /// <returns></returns>
        private static string[] GetRestrictedColumnsForAddOrUpdate()
        {
            return [
                Constant.Field.Uid,
                Constant.Field.CreatedBy,
                Constant.Field.CreatedOn,
                Constant.Field.UpdatedBy,
                Constant.Field.UpdatedOn,
                Constant.Field.IsDeleted,
                Constant.Field.DeletedOn,
                Constant.Field.TenantId];
        }

        /// <summary>
        ///  Converts a view model to an entity and checks if any properties were changed during the conversion.
        /// </summary>
        /// <returns>A properties containing the updated entity and a boolean indicating whether any properties were changed.</returns>
        public static (T Entity, bool IsChanged) CheckChanges<T, Tvm>(this Tvm model, T entity)
        {
            ArgumentNullException.ThrowIfNull(model, nameof(model));
            bool isChanged = false;

            PropertyInfo[] sourceProperties = model.GetType().GetProperties();
            PropertyInfo[] destinationProperties = entity?.GetType().GetProperties()!;
            string[] restrictedColumns = GetRestrictedColumnsForAddOrUpdate();

            foreach (PropertyInfo pi in destinationProperties)
            {
                PropertyInfo sourcePi = sourceProperties.FirstOrDefault(x => x.Name == pi.Name && !restrictedColumns.Contains(pi.Name))!;
                if (sourcePi != null && sourcePi.PropertyType == pi.PropertyType)
                {
                    var sourceValue = sourcePi.GetValue(model);
                    var destValue = pi.GetValue(entity);
                    if (!Equals(sourceValue, destValue))
                    {
                        pi.SetValue(entity, sourceValue);
                        isChanged = true;
                    }
                }
            }

            return (entity, isChanged);
        }
        #endregion
    }
}
