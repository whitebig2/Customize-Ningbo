using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Customize_Ningbo_Service.Models.Tool
{
    public static class LinqExtenstions
    {
        public static bool In<T>(this T obj, IEnumerable<T> collection) 
        {
            var result = false;
            foreach (var item in collection)
            {
                result |= item.Equals(obj);
            }
            return result;
        }

        public static IEnumerable<TSource> DistinctBy<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
        {
            var identifiedKeys = new HashSet<TKey>();
            return source.Where(element => identifiedKeys.Add(keySelector(element)));
        }
    }
}
