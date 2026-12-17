using System;
using System.Collections.Generic;
using System.Text;

namespace DataLayer.QueryObjects
{
    public static class GenericPaging
    {
        public static IQueryable<T> Page<T>(this IQueryable<T> query,
            int pageNumZeroStarts, int pageSize)
        {
            if (pageSize == 0)
                throw new ArgumentOutOfRangeException("pageSize cannot be zero.");

            if (pageNumZeroStarts != 0)
                query = query.Skip(pageNumZeroStarts * pageSize);

            return query.Take(pageSize);
        }
    }
}
