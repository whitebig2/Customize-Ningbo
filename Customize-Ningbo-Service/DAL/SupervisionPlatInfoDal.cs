using Customize_Ningbo_Service.Models.DataModels;
using LinqKit;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Threading.Tasks;
using NLog;
using System.Linq.Expressions;
using System.Reflection;

namespace Customize_Ningbo_Service.DAL
{
    using Models.Tool;


    /// <summary>
    /// 执法平台信息处理类
    /// </summary>
    public class SupervisionPlatInfoDal : BaseDal<SupervisionPlatInfo>
    {
        private NingBoServeContext _dbContext;
        private static Dictionary<Guid, string> dicAreaInfo = new Dictionary<Guid, string>();
        private static List<BureauInfo> bureauInfoList = new List<BureauInfo>();


        /// <summary>
        /// 初始化数据库链接
        /// </summary>
        /// <param name="dbContext"></param>
        public SupervisionPlatInfoDal(NingBoServeContext dbContext)
        {
            this._dbContext = dbContext;
            base.Logger = LogManager.GetCurrentClassLogger();
            if (dicAreaInfo.Count < 1)
            {
                dicAreaInfo = _dbContext.AreaInfos.ToDictionary(x => x.AreaInfoId, x => x.AreaInfoName);
            }
            if (bureauInfoList.Count < 1)
            {
                bureauInfoList = _dbContext.BureauInfos.ToList();
            }
        }

        /// <summary>
        /// 新增/修改执法平台信息
        /// </summary>
        /// <param name="json">
        /// <returns>{true/错误信息}</returns>
        public async Task<object> UpsertAsync(JArray json)
        {
            try
            {
                dynamic jArr = json;
                var list = new List<SupervisionPlatInfo>(json.Count);
                using (_dbContext)
                {
                    foreach (var js in jArr)
                    {
                        //数据处理状态，add/upd
                        Guid id = js.id;
                        string rstate = js.rowState;
                        string areaId = js.areaId;

                        SupervisionPlatInfo i = null;
                        if (rstate == "add")
                        {
                            i = new SupervisionPlatInfo();
                        }
                        else
                        {
                            i = await _dbContext.SupervisionPlatInfos.FindAsync(id);
                        }
                        i.AreaID = js.areaId;
                        i.OneClassName = js.oneClassName;
                        i.TwoClassName = js.twoClassName;
                        i.ThreeClassName = js.threeClassName;
                        i.Value = js.value;
                        if (rstate == "add") _dbContext.SupervisionPlatInfos.Add(i);
                        list.Add(i);
                        await _dbContext.SaveChangesAsync();
                    }
                }
                return new { success = true, records = list };
            }
            catch (Exception ex)
            {
                Logger.Error(ex);
                return ex.Message;
            }
        }

        /// <summary>
        /// 根据指定条件获取列表记录
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public async Task<object> GetListAsync(JObject json)
        {
            try
            {
                dynamic js = json;
                string oneClassName = js.oneClassName;
                string twoClassName = js.twoClassName;
                string threeClassName = js.threeClassName;
                int? pageIndex = js.pageIndex; if (!pageIndex.HasValue) pageIndex = -1;
                int? pageSize = js.pageSize; if (!pageSize.HasValue) pageSize = 10;
                using (_dbContext)
                {
                    var whereExp = PredicateBuilder.New<SupervisionPlatInfo>(true);
                    if (!string.IsNullOrWhiteSpace(oneClassName))
                    {
                        whereExp = whereExp.And(x => x.OneClassName == oneClassName || x.OneClassName.Contains(oneClassName));
                    }
                    if (!string.IsNullOrWhiteSpace(twoClassName))
                    {
                        whereExp = whereExp.And(x => x.TwoClassName == twoClassName || x.TwoClassName.Contains(twoClassName));
                    }
                    if (!string.IsNullOrWhiteSpace(threeClassName))
                    {
                        whereExp = whereExp.And(x => x.ThreeClassName == threeClassName || x.ThreeClassName.Contains(threeClassName));
                    }
                    var data = await _dbContext.SupervisionPlatInfos.AsNoTracking().Where(whereExp).Select(x => new
                    {
                        id = x.SupervisionPlatID,
                        areaId = x.AreaID,
                        oneClassName = x.OneClassName,
                        twoClassName = x.TwoClassName,
                        threeClassName = x.ThreeClassName,
                        value = x.Value,
                    }).ToListAsync();
                    //分页处理
                    var result = await base.GetPagedList(data, pageIndex, pageSize);
                    return await ToQR(result);
                }
            }
            catch (Exception ex)
            {
                Logger.Error(ex);
                return ex.Message;
            }
        }
        /// <summary>
        /// 获取统计信息
        /// </summary>
        /// <param name="json"></param>
        /// <returns>
        /// </returns>
        public async Task<object> GetStatistics(JObject json)
        {
            dynamic result = new ExpandoObject();
            try
            {
                dynamic js = json;
                int? pageIndex = js.pageIndex; if (!pageIndex.HasValue) pageIndex = -1;
                int? pageSize = js.pageSize; if (!pageSize.HasValue) pageSize = 10;
                using (_dbContext)
                {
                    var data = _dbContext.SupervisionPlatInfos.AsNoTracking().AsEnumerable().AsParallel()
                                                     .GroupBy(g => new { g.OneClassName, g.TwoClassName, g.ThreeClassName })
                                                     .Select(t =>
                                                     {
                                                         var notIn = new[] { "重点污染源家数", "重点污染源点位数" };
                                                         dynamic obj = new ExpandoObject();
                                                         obj.oneClassName = t.Key.OneClassName;
                                                         obj.twoClassName = t.Key.TwoClassName;
                                                         obj.threeClassName = t.Key.ThreeClassName;
                                                         if ((t.Key.OneClassName == "行政执法" && t.Key.TwoClassName == "五类案件数") ||
                                                             (t.Key.OneClassName == "信访管理" && t.Key.TwoClassName == "信访类别") ||
                                                            (t.Key.OneClassName == "污染监控" && t.Key.TwoClassName == "自动监控") && !notIn.Any(x => x == t.Key.ThreeClassName))
                                                             obj.value = t.FirstOrDefault(x => x.OneClassName == t.Key.OneClassName && x.TwoClassName == t.Key.TwoClassName && x.ThreeClassName == t.Key.ThreeClassName)?.Value;
                                                         else if (t.Key.ThreeClassName == "满意率")
                                                         {
                                                             obj.threeClassName = t.Key.ThreeClassName;
                                                             obj.value = t.Where(x => x.OneClassName == "信访管理" && x.TwoClassName == "区县管理" && x.ThreeClassName == "满意率").Select(x => x.Value).Average();
                                                         }
                                                         else
                                                             obj.value = t.Where(x => x.OneClassName == t.Key.OneClassName && x.TwoClassName == t.Key.TwoClassName && x.ThreeClassName == t.Key.ThreeClassName).Sum(x => x.Value);
                                                         return obj;
                                                     }).ToList();
                    var yhNum = _dbContext.SupervisionPlatInfos.Where(x => x.OneClassName == "应急管理" && x.TwoClassName == "隐患排查" && x.ThreeClassName.Contains("隐患数量")).Sum(x => x.Value);
                    var yhzgNum = _dbContext.SupervisionPlatInfos.Where(x => x.OneClassName == "应急管理" && x.TwoClassName == "隐患排查" && x.ThreeClassName.Contains("隐患整改数")).Sum(x => x.Value);
                    var yhzgRate = (yhzgNum.HasValue && yhzgNum.Value > 0) ? yhNum / yhzgNum * 100 : 0;
                    dynamic item = new ExpandoObject();
                    item.oneClassName = "应急管理";
                    item.twoClassName = "隐患排查";
                    item.threeClassName = "整改率";
                    item.value = yhzgRate;
                    data.Add(item);
                    var dic = data.ToDictionary(x => $"{x.oneClassName}-{x.twoClassName}-{x.threeClassName}", x => x.value);
                    result = DictionaryToObject(dic);
                }
            }
            catch (Exception ex)
            {
                Logger.Error(ex);
                return ex.Message;
            }
            return await Task.FromResult<object>(result);
        }
        /// <summary>
        /// 导航仓带区域
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public async Task<object> GetStatisticsWthArea(JObject json)
        {
            try
            {
                if (!json.HasValues)
                    throw new ArgumentException($"parameter {nameof(json)} can not be empty");
                var pars = json.Properties().Where(p => p.HasValues).ToDictionary(x => x.Name, x => x.Value.ToObject<string>(), StringComparer.OrdinalIgnoreCase);
                using (_dbContext)
                {
                    var whereExp = BuildExp(pars, true);
                    var data = await _dbContext.SupervisionPlatInfos.Where(whereExp).ToListAsync();
                    var list = data.Select(t => new
                    {
                        name = (t.AreaID.HasValue && dicAreaInfo.ContainsKey(t.AreaID.Value)) ? dicAreaInfo[t.AreaID.Value] : "",
                        value = t.Value ?? default,
                    }).Where(t => !t.name.IsNullOrWhiteSpace()).DistinctBy(x => x.name).ToList<dynamic>();

                    list = (from x1 in list
                            join x2 in bureauInfoList
                            on x1.name equals x2.BureauInfoName
                            orderby x2.BureauInfoIndex
                            select x1).ToList();

                    return await ToQR(list);
                }
            }
            catch (Exception ex)
            {
                Logger.Error(ex);
                return ex.Message;
            }
        }
        /// <summary>
        /// 导航仓不带区域
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public async Task<object> GetStattStatisticsNotArea(JObject json)
        {
            try
            {
                if (!json.HasValues)
                    throw new ArgumentException($"parameter {nameof(json)} can not be empty");
                var pars = json.Properties().Where(p => p.HasValues).ToDictionary(x => x.Name, x => x.Value.ToObject<string>(), StringComparer.OrdinalIgnoreCase);
                using (_dbContext)
                {
                    var whereExp = PredicateBuilder.New<SupervisionPlatInfo>(true);
                    if (pars.ContainsKey(nameof(SupervisionPlatInfo.OneClassName)))
                    {
                        whereExp = whereExp.And(t => t.OneClassName == pars[nameof(SupervisionPlatInfo.OneClassName)]);
                    }
                    if (pars.ContainsKey(nameof(SupervisionPlatInfo.TwoClassName)))
                    {
                        whereExp = whereExp.And(t => t.TwoClassName == pars[nameof(SupervisionPlatInfo.TwoClassName)]);
                    }
                    if (pars.ContainsKey(nameof(SupervisionPlatInfo.ThreeClassName)))
                    {
                        whereExp = whereExp.And(t => t.ThreeClassName.Contains(pars[nameof(SupervisionPlatInfo.ThreeClassName)]));
                    }
                    var data = await _dbContext.SupervisionPlatInfos.Where(whereExp).Select(t => new
                    {
                        name = t.ThreeClassName,
                        value = t.Value,
                    }).ToListAsync();
                    return await ToQR(data);
                }
            }
            catch (Exception ex)
            {
                Logger.Error(ex);
                return ex.Message;
            }
        }

        private ExpressionStarter<SupervisionPlatInfo> BuildEqualExp(Dictionary<string, string> pars)
        {
            var xParameter = Expression.Parameter(typeof(SupervisionPlatInfo), "x");
            var propNames = typeof(SupervisionPlatInfo).GetProperties(BindingFlags.Public | BindingFlags.Instance).Select(p => p.Name).ToList();
            var whereExp = PredicateBuilder.New<SupervisionPlatInfo>(true);
            foreach (var (k, v) in pars)
            {
                var n = propNames.Find(p => string.Compare(k, p, true) == 0);
                if (!n.IsNullOrWhiteSpace())
                {
                    var propExp = Expression.Property(xParameter, n);
                    var constantExp = Expression.Constant(v);
                    Expression body = Expression.Equal(propExp, constantExp);
                    var lambda = Expression.Lambda<Func<SupervisionPlatInfo, bool>>(body, xParameter);
                    whereExp = whereExp.And(lambda);
                }
            }
            return whereExp;
        }
        private ExpressionStarter<SupervisionPlatInfo> BuildExp(Dictionary<string, string> pars, bool isWithArea = false)
        {
            var xParameter = Expression.Parameter(typeof(SupervisionPlatInfo), "x");
            var propNames = typeof(SupervisionPlatInfo).GetProperties(BindingFlags.Public | BindingFlags.Instance).Select(p => p.Name).ToList();
            var whereExp = PredicateBuilder.New<SupervisionPlatInfo>(true);
            try
            {
                foreach (var (k, v) in pars)
                {
                    var n = propNames.Find(p => string.Compare(k, p, true) == 0);
                    if (!n.IsNullOrWhiteSpace())
                    {
                        var propExp = Expression.Property(xParameter, n);
                        var constantExp = Expression.Constant(v);
                        Expression body = null;

                        if (!string.Equals(k, nameof(SupervisionPlatInfo.ThreeClassName), StringComparison.OrdinalIgnoreCase))
                            body = Expression.Equal(propExp, constantExp);
                        else if (string.Equals( k, nameof(SupervisionPlatInfo.ThreeClassName),StringComparison.OrdinalIgnoreCase) && isWithArea)
                        {
                            var method = typeof(string).GetMethod(nameof(string.Contains), new[] { typeof(string) });
                            body = Expression.Call(propExp, method, Expression.Constant(v)); //x=>x.ThreeClassName.Contains(v)
                        }
                        var lambda = Expression.Lambda<Func<SupervisionPlatInfo, bool>>(body, xParameter);
                        whereExp = whereExp.And(lambda);
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Error(ex);
            }
            return whereExp;
        }


        private static dynamic DictionaryToObject(IDictionary<String, Object> dictionary)
        {
            var expandoObj = new ExpandoObject();
            var expandoObjCollection = (ICollection<KeyValuePair<String, Object>>)expandoObj;

            foreach (var keyValuePair in dictionary)
            {
                expandoObjCollection.Add(keyValuePair);
            }
            dynamic eoDynamic = expandoObj;
            return eoDynamic;
        }

    }
}
