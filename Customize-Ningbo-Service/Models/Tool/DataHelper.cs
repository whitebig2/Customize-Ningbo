using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Customize_Ningbo_Service.Models.Tool
{
    public class DataHelper
    {
        /// <summary>
        /// 多表事务存储
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="q"></param>
        /// <param name="table"></param>
        /// <param name="primarykeyname"></param>
        /// <param name="populateCB"></param>
        /// <param name="removeCB"></param>
        /// <param name="InArray"></param>
        /// <param name="subitemcreatedelsewhere"></param>
        /// <returns></returns>
        public static async Task ProcessSubItems<T>(IQueryable<T> q, DbSet<T> table,
              string primarykeyname, Action<T, JObject> populateCB, Action<T> removeCB, JArray InArray, bool subitemcreatedelsewhere = false) where T : class
        {
            InArray = InArray ?? new JArray();

            var list = await q.ToListAsync();

            Dictionary<Guid, T> dict = new Dictionary<Guid, T>();
            foreach (var i in list)
            {
                Guid id = (Guid)i.GetType().GetProperty(primarykeyname).GetValue(i, null);
                dict.Add(id, i);
            }

            foreach (JObject a in InArray)
            {
                dynamic j = a;
                Guid id = j.id;
                string rs = j.rowState;
                T i = null;

                if (rs == "add")
                {
                    if (subitemcreatedelsewhere) i = await table.FindAsync(id);
                    else i = Activator.CreateInstance<T>();
                }
                else
                {
                    i = dict[id];
                }

                if (populateCB != null) populateCB.Invoke(i, a);

                if (rs == "add" && !subitemcreatedelsewhere) table.Add(i);

                if (dict.ContainsKey(id)) dict.Remove(id);
            }

            foreach (var i in dict.Values)
            {
                if (removeCB != null) removeCB.Invoke(i);
                table.Remove(i);
            }
        }

    }
}
