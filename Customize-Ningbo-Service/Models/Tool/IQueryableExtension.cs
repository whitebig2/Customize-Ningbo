using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace Customize_Ningbo_Service.Models.Tool
{
    public class PagedInfo<T>
    {
        public int Totals { get; set; }
        public IEnumerable<T> Items { get; set; }
    }
    public static class IQueryableExtension
    {
        public static IQueryable<T> PageFetch<T>(this IQueryable<T> q, int pageIndex, int pageSize = 15)
        {
            /*
            if (pageIndex < 0)
            {
                pageIndex = 0;
            }
             * */
            if (pageSize <= 0)
            {
                pageSize = 20;
            }
            if (pageIndex < 0)
            {
                return q;
            }
            else
            {
                return q.Skip(pageIndex * pageSize).Take(pageSize);
            }
        }

        public static IQueryable<T> SearchKey<T>(this IQueryable<T> q, string searchkey, Func<string, Expression<Func<T, bool>>> predicate)
        {
            if (!string.IsNullOrEmpty(searchkey))
            {
                var key = searchkey.ToLower();
                return q.Where(predicate(key));
            }
            return q;
        }
    }

    public static class DbSetExtension
    {
        public static async Task<bool> TryGetById<TEntity>(this DbSet<TEntity> db, Guid id, Action<TEntity> opt) where TEntity : class
        {
            var obj = await db.FindAsync(id);
            if (obj == null)
            {
                return false;
            }
            else
            {
                if (opt != null)
                {
                    opt(obj);
                }
                return true;
            }
        }

        public static async Task<bool> DeleteById<TEntity>(this DbSet<TEntity> db, Guid id) where TEntity : class
        {
            return await TryGetById(db, id, obj =>
            {
                db.Remove(obj);
            });
        }

        public static async Task<bool> TryUpdateById<TEntity>(this DbSet<TEntity> db, Guid id, Action<TEntity> setOpt) where TEntity : class
        {
            return await TryGetById(db, id, obj =>
            {
                setOpt(obj);
            });
        }
        public static async Task<T> GetDetailById<TEntity, T>(this DbSet<TEntity> db, Guid id, Func<TEntity, T> objFun)
            where TEntity : class
            where T : class
        {
            var obj = await db.FindAsync(id);
            if (obj == null)
            {
                return null;
            }
            else
            {
                return objFun(obj);
            }
        }
    }
}