using Customize_Ningbo_Service.Models.DataModels;
using LinqKit;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Threading.Tasks;
#nullable enable

namespace Customize_Ningbo_Service.DAL
{
    using Models.Tool;
    using NLog;

    /// <summary>
    /// 执法平台信息处理类
    /// </summary>
    public class BureauInfoDal : BaseDal<BureauInfo>
    {
        private NingBoServeContext _dbContext;
        /// <summary>
        /// 初始化数据库链接
        /// </summary>
        /// <param name="dbContext"></param>
        public BureauInfoDal(NingBoServeContext dbContext)
        {
            this._dbContext = dbContext;
            base.Logger = LogManager.GetCurrentClassLogger();
        }

        /// <summary>
        /// 根据指定条件获取列表记录
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public async Task<object> GetListAsync(JObject? json)
        {
            try
            {
                var data = new List<dynamic>();
                if (!json.IsNull() && json.HasValues)
                {
                    dynamic js = json;
                    Guid? id = js?.id;
                    string bureauInfoName = js.bureauInfoName;
                    int? pageIndex = js.pageIndex; if (!pageIndex.HasValue) pageIndex = -1;
                    int? pageSize = js.pageSize; if (!pageSize.HasValue) pageSize = 10;

                    using (_dbContext)
                    {
                        var whereExp = PredicateBuilder.New<BureauInfo>(true);
                        if (id.HasValue)
                        {
                            whereExp = whereExp.And(x => x.BureauInfoId == id.Value);
                        }
                        if (!string.IsNullOrWhiteSpace(bureauInfoName))
                        {
                            whereExp = whereExp.And(x => x.BureauInfoName == bureauInfoName || x.BureauInfoName.Contains(bureauInfoName));
                        }
                        data = await _dbContext.BureauInfos.AsNoTracking().Where(whereExp).Select(x => new
                        {
                            id = x.BureauInfoId,
                            bureauInfoName = x.BureauInfoName,
                        }).ToListAsync<dynamic>();
                        data = await GetPagedList(data, pageIndex, pageSize);
                    }
                }
                else
                {
                    data = await _dbContext.BureauInfos.ToListAsync<dynamic>();
                    data = await GetPagedList(data);
                }
                var result = data;
                return await ToQR(result);
            }
            catch (Exception ex) 
            {
                return ex.Message;
            }
        }
    }
}
