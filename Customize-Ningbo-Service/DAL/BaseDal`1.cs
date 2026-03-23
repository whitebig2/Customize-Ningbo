using LinqKit;
using NLog;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Customize_Ningbo_Service.DAL
{
    using Models.Tool;
    public class BaseDal<T>
    {
        //public BaseDal()
        //{
        //    this._logger = LogManager.GetLogger(typeof(T).Name);
        //}

        protected ILogger Logger { get; set; }

        protected Task<List<T>> GetPagedList<T>(IEnumerable<T> source, int? pageIndex = -1, int? pageSize = 10)
        {
            if (pageIndex.HasValue && pageIndex.Value > -1)
                source = source.Skip(pageIndex.Value * pageSize.Value).Take(pageSize.Value).ToList();
            return Task.FromResult<List<T>>(source.ToList());
        }

        protected Task<PageResult<T>> ToQR<T>(IEnumerable<T> source)
        {
            var pageRes = new PageResult<T>();
            pageRes.list = source?.ToList();
            pageRes.count = source.Count();
            return Task.FromResult(pageRes);
        }

}

    public class PageResult<T>
    {
        public List<T> list { get; set; }
        public int count { get; set; }
    }
}
