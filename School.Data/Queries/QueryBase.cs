using School.Data.Enums;
using School.Data.Filters;
using System.Reflection;

namespace School.Data.Queries
{
    /// <summary>
    /// This class is the base query extention class contains defination for filter, sort, paging
    /// </summary>
    public static class QueryBase
    {
        #region 'Filter'
        /// <summary>
        /// This delegate provides implementation for the where conditions
        /// </summary>
        /// <typeparam name="T">Type of the Entity</typeparam>
        /// <param name="query">IQueryable<T></param>
        /// <param name="keyword">Search Keyword</param>
        /// <returns></returns>
        public delegate IQueryable<T> WhereContains<T>(IQueryable<T> query, string keyword);

        /// <summary>
        /// This method filter the records that contains the query
        /// </summary>
        /// <typeparam name="T">Type of the Entity</typeparam>
        /// <param name="query">IQueryable<T></param>
        /// <param name="filter">Object of the filter class</param>
        /// <param name="whereContains">Where delegate implementation</param>
        /// <returns></returns>
        public static IQueryable<T> Contains<T>(this IQueryable<T> query, Filter filter, WhereContains<T> whereContains)
        {
            if (string.IsNullOrEmpty(filter.Query))
            {
                return query;
            }

            string[] keywords = filter.GetKeywords();
            if (keywords.Length > 1)
            {
                foreach (string keyword in keywords)
                {
                    query = query.Concat(whereContains(query, keyword));
                }

                return query.Distinct();
            }

            return whereContains(query, filter.Query);
        }

        /// <summary>
        /// This delegate provides implementation for the where conditions
        /// </summary>
        /// <typeparam name="T">Type of the Entity</typeparam>
        /// <param name="query">IQueryable<T></param>
        /// <param name="tFilter">Object of the filter class</param>
        /// <param name="keyword">Search Keyword</param>
        /// <returns></returns>
        public delegate IQueryable<T> WhereDate<T, Filter>(IQueryable<T> query, Filter tFilter);

        /// <summary>
        /// This method filter the records that contains the query
        /// </summary>
        /// <typeparam name="T">Type of the Entity</typeparam>
        /// <param name="query">IQueryable<T></param>
        /// <param name="tFilter">Object of the filter class</param>
        /// <param name="whereDate">Where delegate implementation</param>
        /// <returns></returns>
        public static IQueryable<T> FilterDate<T, TFilter>(this IQueryable<T> query, TFilter tFilter, WhereDate<T, TFilter> whereDate)
        {
            Filters.DateFilter filter = (tFilter as Filters.DateFilter)!;

            if (filter?.DateFilterEnum == null)
            {
                filter!.DateFilterEnum = Enums.DateFilter.All;
            }

            return whereDate(query, tFilter);
        }

        /// <summary>
        /// This delegate provides implementation for the where conditions
        /// </summary>
        /// <typeparam name="T">Type of the Entity</typeparam>
        /// <param name="query">IQueryable<T></param>
        /// <param name="tFilter">Object of the filter class</param>
        /// <param name="keyword">Search Keyword</param>
        /// <returns></returns>
        public delegate IQueryable<T> WhereFilter<T, Filter>(IQueryable<T> query, Filter tFilter);

        /// <summary>
        /// This method filter the records that contains the query
        /// </summary>
        /// <typeparam name="T">Type of the Entity</typeparam>
        /// <param name="query">IQueryable<T></param>
        /// <param name="tFilter">Object of the filter class</param>
        /// <param name="whereFilter">Where delegate implementation</param>
        /// <returns></returns>
        public static IQueryable<T> Filter<T, TFilter>(this IQueryable<T> query, TFilter tFilter, WhereFilter<T, TFilter> whereFilter)
        {
            return whereFilter(query, tFilter);
        }
        #endregion

        #region 'Sorting'
        /// <summary>
        /// This method sort the records based on the sort type and sort column name in filter object
        /// </summary>
        /// <typeparam name="T">Type of the Entity</typeparam>
        /// <param name="query">IQueryable<T></param>
        /// <param name="filter">Object of the filter class</param>
        /// <returns></returns>
        public static IQueryable<T> Sort<T>(this IQueryable<T> query, Filter filter)
        {
            if (!string.IsNullOrEmpty(filter.OrderByColumn))
            {
                return query.SortBy(
                    sortExpression: filter.OrderByColumn.GetExpression<T>()!,
                    sortOrder: filter.OrderBy
                    );
            }

            return query;
        }

        /// <summary>
        /// This method provides the sort by expression
        /// </summary>
        /// <typeparam name="T">Type of the Entity</typeparam>
        /// <param name="query">IQueryable<T></param>
        /// <param name="sortExpression">Sort Expression</param>
        /// <param name="sortOrder">OrderBy</param>
        /// <returns></returns>
        public static IQueryable<T> SortBy<T>(this IQueryable<T> query, Func<T, object> sortExpression, OrderBy sortOrder)
        {
            return (sortOrder == OrderBy.ASC
                ? query.OrderBy(sortExpression) as IQueryable<T>
                : query.OrderByDescending(sortExpression) as IQueryable<T>)!;
        }

        /// <summary>
        /// This method returns the expression
        /// </summary>
        /// <typeparam name="T">Type of the Entity</typeparam>
        /// <param name="orderByColumn">Order by column name</param>
        /// <returns></returns>
        public static Func<T, object>? GetExpression<T>(this string orderByColumn)
        {
            Func<T, object>? orderByExpr = null;
            if (!string.IsNullOrEmpty(orderByColumn))
            {
                Type type = typeof(T);

                if (type.GetProperties().Any(prop => prop.Name.Equals(orderByColumn)))
                {
                    PropertyInfo pi = type.GetProperty(orderByColumn)!;
                    orderByExpr = (x => pi.GetValue(x)!);
                }
            }

            return orderByExpr;
        }
        #endregion

        #region 'Paging'
        /// <summary>
        /// This method add paging to the query
        /// </summary>
        /// <typeparam name="T">Type of the entity</typeparam>
        /// <param name="query">IQueryable<T></param>
        /// <param name="filter">Object of the filter class</param>
        /// <returns></returns>
        public static IQueryable<T> Paging<T>(this IQueryable<T> query, Filter filter)
        {
            return query.Skip((filter.Page - 1) * filter.PageSize).Take(filter.PageSize);
        }
        #endregion
    }
}
