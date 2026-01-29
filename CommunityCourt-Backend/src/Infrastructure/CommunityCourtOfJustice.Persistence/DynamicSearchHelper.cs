using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace CommunityCourtOfJustice.Persistence
{
    public static class DynamicSearchHelper
    {

        public static IQueryable<TEntity> ApplyDynamicFilters<TEntity, TFilter>(
    IQueryable<TEntity> query,
    TFilter filter)
        {
            var entityType = typeof(TEntity);
            var filterProps = typeof(TFilter).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            string? sortBy = null;
            string? sortDirection = null;

            foreach (var prop in filterProps)
            {
                var value = prop.GetValue(filter);
                if (value == null) continue;

                if (prop.Name.Equals("SortBy", StringComparison.OrdinalIgnoreCase))
                {
                    sortBy = value.ToString();
                    continue;
                }

                if (prop.Name.Equals("SortDirection", StringComparison.OrdinalIgnoreCase))
                {
                    sortDirection = value.ToString()?.ToLower();
                    continue;
                }

                var entityProp = entityType.GetProperty(prop.Name, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
                if (entityProp == null) continue;

                var param = Expression.Parameter(entityType, "e");
                var left = Expression.Property(param, entityProp);
                var right = Expression.Constant(value, entityProp.PropertyType);

                Expression condition;

                if (entityProp.PropertyType == typeof(string))
                {
                    // For strings: check for null and apply Contains
                    var nullCheck = Expression.NotEqual(left, Expression.Constant(null));
                    var containsMethod = typeof(string).GetMethod("Contains", new[] { typeof(string) })!;
                    var call = Expression.Call(left, containsMethod, Expression.Constant(value.ToString()));
                    condition = Expression.AndAlso(nullCheck, call);
                }
                else
                {
                    // For non-strings: handle nullable types
                    var underlyingType = Nullable.GetUnderlyingType(entityProp.PropertyType) ?? entityProp.PropertyType;
                    var convertedValue = Convert.ChangeType(value, underlyingType);

                    var rightConverted = Expression.Constant(convertedValue, entityProp.PropertyType);
                    condition = Expression.Equal(left, rightConverted);
                }

                var lambda = Expression.Lambda<Func<TEntity, bool>>(condition, param);
                query = query.Where(lambda);
            }

            // Fallback SortBy: CreatedAt (or change as needed)
            sortBy ??= "CreatedAt";
            sortDirection ??= "asc";

            var sortProp = entityType.GetProperty(sortBy, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
            if (sortProp != null)
            {
                var param = Expression.Parameter(entityType, "e");
                var propertyAccess = Expression.Property(param, sortProp);
                var orderByExp = Expression.Lambda(propertyAccess, param);

                var methodName = sortDirection == "desc" ? "OrderByDescending" : "OrderBy";

                var resultExp = Expression.Call(
                    typeof(Queryable),
                    methodName,
                    new[] { entityType, sortProp.PropertyType },
                    query.Expression,
                    Expression.Quote(orderByExp));

                query = query.Provider.CreateQuery<TEntity>(resultExp);
            }

            return query;
        }


    }

}


//using System;
//using System.Linq;
//using System.Linq.Expressions;
//using System.Reflection;

//namespace CommunityCourtOfJustice.Persistence
//{
//    public static class DynamicSearchHelper
//    {
//        public static IQueryable<TEntity> ApplyDynamicFilters<TEntity, TFilter>(
//            IQueryable<TEntity> query,
//            TFilter filter)
//        {
//            var entityType = typeof(TEntity);
//            var filterProps = typeof(TFilter).GetProperties(BindingFlags.Public | BindingFlags.Instance);

//            string? sortBy = null;
//            string? sortDirection = null;

//            foreach (var prop in filterProps)
//            {
//                var value = prop.GetValue(filter);
//                if (value == null) continue;

//                if (prop.Name.Equals("SortBy", StringComparison.OrdinalIgnoreCase))
//                {
//                    sortBy = value.ToString();
//                    continue;
//                }

//                if (prop.Name.Equals("SortDirection", StringComparison.OrdinalIgnoreCase))
//                {
//                    sortDirection = value.ToString()?.ToLower();
//                    continue;
//                }

//                var entityProp = entityType.GetProperty(prop.Name, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
//                if (entityProp == null) continue;

//                var param = Expression.Parameter(entityType, "e");
//                var left = Expression.Property(param, entityProp);

//                Expression condition;

//                if (entityProp.PropertyType == typeof(string))
//                {
//                    var nullCheck = Expression.NotEqual(left, Expression.Constant(null));
//                    var containsMethod = typeof(string).GetMethod("Contains", new[] { typeof(string) })!;
//                    var call = Expression.Call(left, containsMethod, Expression.Constant(value));
//                    condition = Expression.AndAlso(nullCheck, call);
//                }
//                else
//                {
//                    condition = Expression.Equal(left, Expression.Constant(value));
//                }

//                var lambda = Expression.Lambda<Func<TEntity, bool>>(condition, param);
//                query = query.Where(lambda);
//            }

//            // Apply Sorting
//            if (!string.IsNullOrEmpty(sortBy))
//            {
//                var entityProp = entityType.GetProperty(sortBy, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
//                if (entityProp != null)
//                {
//                    var parameter = Expression.Parameter(entityType, "e");
//                    var propertyAccess = Expression.Property(parameter, entityProp);
//                    var orderByExp = Expression.Lambda(propertyAccess, parameter);

//                    var methodName = sortDirection == "desc" ? "OrderByDescending" : "OrderBy";

//                    var resultExp = Expression.Call(
//                        typeof(Queryable),
//                        methodName,
//                        new[] { entityType, entityProp.PropertyType },
//                        query.Expression,
//                        Expression.Quote(orderByExp));

//                    query = query.Provider.CreateQuery<TEntity>(resultExp);
//                }
//            }

//            return query;
//        }
//    }
//}











//    public static IQueryable<TEntity> ApplyDynamicFilters<TEntity, TFilter>(
//    IQueryable<TEntity> query,
//    TFilter filter)
//{
//    var entityType = typeof(TEntity);
//    var filterProps = typeof(TFilter).GetProperties(BindingFlags.Public | BindingFlags.Instance);

//    string? sortBy = null;
//    string? sortDirection = null;

//    foreach (var prop in filterProps)
//    {
//        var value = prop.GetValue(filter);
//        if (value == null) continue;

//        if (prop.Name.Equals("SortBy", StringComparison.OrdinalIgnoreCase))
//        {
//            sortBy = value.ToString();
//            continue;
//        }

//        if (prop.Name.Equals("SortDirection", StringComparison.OrdinalIgnoreCase))
//        {
//            sortDirection = value.ToString()?.ToLower();
//            continue;
//        }

//        var entityProp = entityType.GetProperty(prop.Name, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);
//        if (entityProp == null) continue;

//        var param = Expression.Parameter(entityType, "e");
//        var left = Expression.Property(param, entityProp);

//        Expression condition;

//        if (entityProp.PropertyType == typeof(string))
//        {
//            var nullCheck = Expression.NotEqual(left, Expression.Constant(null));
//            var containsMethod = typeof(string).GetMethod("Contains", new[] { typeof(string) })!;
//            var call = Expression.Call(left, containsMethod, Expression.Constant(value));
//            condition = Expression.AndAlso(nullCheck, call);
//        }
//        else
//        {
//            condition = Expression.Equal(left, Expression.Constant(value));
//        }

//        var lambda = Expression.Lambda<Func<TEntity, bool>>(condition, param);
//        query = query.Where(lambda);
//    }

//    // Fallback to "Id" if SortBy is null or empty
//    sortBy ??= "SubscriptionId";
//    sortDirection ??= "asc";

//    var sortProp = entityType.GetProperty(sortBy, BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance);

//    if (sortProp != null)
//    {
//        var param = Expression.Parameter(entityType, "e");
//        var propertyAccess = Expression.Property(param, sortProp);
//        var orderByExp = Expression.Lambda(propertyAccess, param);

//        var methodName = sortDirection == "desc" ? "OrderByDescending" : "OrderBy";

//        var resultExp = Expression.Call(
//            typeof(Queryable),
//            methodName,
//            new[] { entityType, sortProp.PropertyType },
//            query.Expression,
//            Expression.Quote(orderByExp));

//        query = query.Provider.CreateQuery<TEntity>(resultExp);
//    }

//    return query;
//}