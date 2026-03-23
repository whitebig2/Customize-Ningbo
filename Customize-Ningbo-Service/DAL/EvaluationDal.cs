using Customize_Ningbo_Service.Models.DataModels;
using Customize_Ningbo_Service.Models.Tool;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Customize_Ningbo_Service.DAL
{
    /// <summary>
    /// 行政执法履职量化评估规则
    /// </summary>
    public class EvaluationDal
    {
        private NingBoServeContext dbContext;
        private readonly IMemoryCache _cache;
        /// <summary>
        /// 初始化数据库链接
        /// </summary>
        /// <param name="dbContext"></param>
        /// <param name="cache"></param>
        public EvaluationDal(NingBoServeContext dbContext, IMemoryCache cache)
        {
            this.dbContext = dbContext;
           _cache= cache;
        }


        /// <summary>
        /// 获取树状图
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public async Task<BackParameter> GetEvaluationTreeList(JObject json)
        {
            var BP = new BackParameter();
            try
            {
                dynamic js = json;
                int? pageIndex = js.pageIndex; if (!pageIndex.HasValue) pageIndex = -1;
                int? pageSize = js.pageSize; if (!pageSize.HasValue) pageSize = 10;
                using (var db = new NingBoServeContext())
                {
                    var treeList = db.EvaluationColumns.Select(x=>new GetEvaluationTreeDTO { 
                    column=x.EvaluationColumnColumn,
                    score=x.EvaluationColumnScore,
                    createId=x.EvaluationColumnCreateId,
                    createTime=x.EvaluationColumnCreateTime,
                    createUser=x.EvaluationColumnCreateUser,
                    id=x.EvaluationColumnId,
                    informant=x.EvaluationColumnInformant,
                    officeId=x.EvaluationColumnOfficeId,
                    parentId=x.EvaluationColumnParentId,
                    remark=x.EvaluationColumnRemark,
                    updateId=x.EvaluationColumnUpdateId,
                    updateTime=x.EvaluationColumnUpdateTime,
                    updateUser=x.EvaluationColumnUpdateUser,
                    calculatedDimension = x.EvaluationColumnCalculatedDimension,
                    calculation = x.EvaluationColumnCalculation,
                    calculationType = x.EvaluationColumnCalculationType,
                    code=x.EvaluationColumnCode,
                    index=x.EvaluationColumnIndex,
                    rankingOrder=x.EvaluationColumnRankingOrder
                    }).ToList();
                   
                    await SetProperty(treeList);
                    var BackTreeList= TreeHelper.BuildTree(treeList);
                    if (pageIndex > -1)
                    {
                        BackTreeList = BackTreeList.Skip(pageIndex.Value * pageSize.Value).Take(pageSize.Value).ToList();
                    }
                    BP.Count = BackTreeList.Count();
                    BP.Back= TreeHelper.BuildTree(treeList);
                    return BP;
                    async Task SetProperty(List<GetEvaluationTreeDTO> _list)
                    {
                        var ids = _list.Select(x => x.id).ToList();
                        var allRules = await db.EvaluationRuless
                            .Where(x => ids.Contains(x.EvaluationRulesColumnId))
                            .ToListAsync();

                        _list.ForEach(aData =>
                        {
                            var RulesValues = allRules
                                .Where(x => x.EvaluationRulesColumnId == aData.id)
                                .Select(x => new {
                                    
                                    rulesCode=x.EvaluationRulesCode,
                                    columnId=x.EvaluationRulesColumnId,
                                    createId=x.EvaluationRulesCreateId,
                                    createTime=x.EvaluationRulesCreateTime,
                                    createUser=x.EvaluationRulesCreateUser,
                                    historyCalculation = x.EvaluationRulesHistoryCalculation,
                                    historyDuration=x.EvaluationRulesHistoryDuration,
                                    historyDurationType=x.EvaluationRulesHistoryDurationType,
                                    historyType=x.EvaluationRulesHistoryType,
                                    rulesId=x.EvaluationRulesId,
                                    lowerLimit=x.EvaluationRulesLowerLimit,
                                    ranking=x.EvaluationRulesRanking,                                   
                                    score= x.EvaluationRulesScore,
                                    scoringType=x.EvaluationRulesScoringType,
                                    updateId=x.EvaluationRulesUpdateId,
                                    updateTime=x.EvaluationRulesUpdateTime,
                                    updateUser=x.EvaluationRulesUpdateUser,
                                    upperLimit=x.EvaluationRulesUpperLimit
                                })
                                .ToList();

                            aData.detail = RulesValues;
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                BP.State = false;
                BP.Back = ex.Message;
                return BP;
            }
        }

        /// <summary>
        /// 新增修改
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public async Task<BackParameter> AddOrUpdateEvaluation(JObject json) {
            try
            {
                dynamic j = json;
                //数据处理状态，add/upd
                string rstate = j.rowState;
                Guid id = j.id;
                JArray detail = j.detail;
                using (var db = new NingBoServeContext())
                {
                    EvaluationColumn i = null;

                    if (rstate == "add")
                    {
                        i = new EvaluationColumn();
                        i.EvaluationColumnCreateTime = DateTime.Now;//创建时间
                        i.EvaluationColumnCreateId = j.userId;//创建人id
                        i.EvaluationColumnCreateUser = j.userName;//创建人
                    }
                    else
                    {
                        i = await (from o in db.EvaluationColumns
                                   where o.EvaluationColumnId == id
                                   select o).FirstOrDefaultAsync();
                        i.EvaluationColumnUpdateTime = DateTime.Now;//修改时间
                        i.EvaluationColumnUpdateId = j.userId;//修改人id
                        i.EvaluationColumnUpdateUser = j.userName;//修改人id
                    }
                    i.EvaluationColumnId = id;//环境行政处罚及刑事案件月报记录id                  
                    i.EvaluationColumnColumn = j.column;
                    i.EvaluationColumnLevel = j.level;
                    i.EvaluationColumnParentId = j.parentId;
                    i.EvaluationColumnOfficeId = j.officeId;
                    i.EvaluationColumnInformant = j.informant;
                    i.EvaluationColumnRemark = j.remark;
                    i.EvaluationColumnScore = j.score;
                    i.EvaluationColumnCode = j.code;
                    i.EvaluationColumnIndex = j.index;
                    i.EvaluationColumnCalculation = j.calculation;
                    i.EvaluationColumnCalculationType = j.calculationType;
                    i.EvaluationColumnRankingOrder = j.rankingOrder;
                    i.EvaluationColumnCalculatedDimension = j.calculatedDimension;
                    if (rstate == "add") db.EvaluationColumns.Add(i);

                    //添加子表数据
                    var rulesIdList = db.EvaluationRuless.Where(x => x.EvaluationRulesColumnId == id).Select(x => x.EvaluationRulesId).ToList();
                    rulesIdList.ForEach(x =>
                    {
                        //更新时删除原有数据
                        if (rstate == "upd")
                        {
                            var z = db.EvaluationRuless.DeleteById(x);
                        }
                    });
                    if (detail != null)
                    {
                        //新增子表数据
                        foreach (dynamic a in detail)
                        {
                            EvaluationRules i2 = new EvaluationRules();
                            i2.EvaluationRulesId = a.id;
                            i2.EvaluationRulesColumnId = id;
                            i2.EvaluationRulesScoringType = a.scoringType;
                            i2.EvaluationRulesRanking = a.ranking;
                            i2.EvaluationRulesUpperLimit = a.upperLimit;
                            i2.EvaluationRulesLowerLimit = a.lowerLimit;
                            i2.EvaluationRulesCode = a.code;
                            i2.EvaluationRulesScore = a.score;
                            i2.EvaluationRulesHistoryType = a.historyType;
                            i2.EvaluationRulesHistoryDuration = a.historyDuration;
                            i2.EvaluationRulesHistoryDurationType = a.historyDurationType;
                            i2.EvaluationRulesHistoryCalculation = a.historyCalculation;
                            i2.EvaluationRulesCreateTime = DateTime.Now;
                            i2.EvaluationRulesCreateUser = j.userName;
                            i2.EvaluationRulesCreateId = j.userId;
                            db.EvaluationRuless.Add(i2);
                        }
                    }
                    await db.SaveChangesAsync();
                    ////修改后更新缓存
                    //var newColumn = await db.EvaluationColumns.ToListAsync();
                    //var newRule = await db.EvaluationRuless.ToListAsync();
                    //_cache.Set(ColumnCacheKey, newColumn);
                    //_cache.Set(RuleCacheKey, newRule);
                    return new BackParameter { State=true,Back=true};
                }
            }
            catch (Exception ex)
            {
                return new BackParameter { State=false,Back=ex.Message};
            }
        }


        #region 计算各区县评分
        /// <summary>
        /// 获取扣分详情
        /// </summary>
        public async Task<BackParameter> GetDeductMarksDetail(string code,DateTime startDate, DateTime endDate,List<EvaluationColumn> EvaluationColumns, List<EvaluationRules> EvaluationRuless) {
            try
            {
                var back = new object();
                using (var db = new NingBoServeContext())
                {
                    var ColSonList = EvaluationColumns.Where(x => x.EvaluationColumnCode == code && x.EvaluationColumnIndex != null).OrderBy(x => x.EvaluationColumnIndex).ToList();
                    switch (code) {
                        case "SpecialProblem"://专项行动
                            back=await GetSpecialProblem( ColSonList, startDate, endDate, EvaluationRuless);
                            break;
                        case "AutoMonNum"://自动监控查处数
                            back= await GetAutoMonNum(ColSonList, startDate, endDate, EvaluationRuless);
                            break;
                        case "TransferCase"://移交案件（暂时没有数据来源不给分）
                            back = await GetTransferCase(ColSonList, startDate, endDate, EvaluationRuless);
                            break;
                        case "AssignedProblem"://交办问题整改数（暂时没有数据来源不给分）
                            back = await GetAssignedProblem(ColSonList, startDate, endDate, EvaluationRuless);
                            break;
                        case "LawEnforcement"://违法纠正力度值
                            back=await GetLawEnforcement(ColSonList, startDate, endDate, EvaluationRuless);
                            break;
                        case "MilieuPunish"://五类案件
                            back = await GetMilieuPunish(ColSonList, startDate, endDate, EvaluationRuless);
                            break;
                        case "TypicalCase"://典型案例评估值
                            back = await GetTypicalCase(ColSonList, startDate, endDate, EvaluationRuless);
                            break;
                        case "CaseEntry"://执法信息化应用评估值
                            back = await GetCaseEntry(ColSonList, startDate, endDate, EvaluationRuless);
                            break;
                        case "TheExposure"://曝光督办
                            back =await GetTheExposure(ColSonList, startDate, endDate, EvaluationRuless);
                            break;
                        case "DoubleRandom"://"双随机"专项稽查评估值
                            back = await GetDoubleRandom(ColSonList, startDate, endDate, EvaluationRuless);
                            break;
                        case "BooksChecking"://案卷稽查发现问题数
                            back = await GetBooksChecking(ColSonList, startDate, endDate, EvaluationRuless);
                            break;
                        case "Petition"://环境信访
                            back = await GetPetition(ColSonList, startDate, endDate, EvaluationRuless);
                            break;
                        case "PetitionSatisfaction"://信访满意率
                            back = await GetPetitionSatisfaction(ColSonList, startDate, endDate, EvaluationRuless);
                            break;
                        case "HiddenDanger"://隐患排查发现率
                            back=await GetHiddenDanger(ColSonList, startDate, endDate, EvaluationRuless);
                            break;
                        case "Abarbeitung"://整改闭环数
                            back = await GetAbarbeitung(ColSonList, startDate, endDate, EvaluationRuless);
                            break;
                        case "PositiveList"://正面清单及培育企业服务值
                            back = await GetPositiveList(ColSonList, startDate, endDate, EvaluationRuless);
                            break;
                        case "Satisfaction"://满意度
                            back = await GetSatisfaction(ColSonList, startDate, endDate, EvaluationRuless);
                            break;
                        case "PlusminusGrade"://加减分
                            back = await GetPlusminusGrade(ColSonList, startDate, endDate, EvaluationRuless);
                            break;



                    }
                    return new BackParameter { State = true, Back = back };
                }
            }
            catch (Exception ex) {
                return new BackParameter { State = false, Back =code+"评分逻辑出错！" + ex.Message };
            }
        }
        /// <summary>
        /// 专项行动
        /// </summary>
        /// <param name="ColSonList"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="EvaluationRuless"></param>
        /// <returns></returns>
        private async Task<object> GetSpecialProblem(List<EvaluationColumn> ColSonList,DateTime startDate,DateTime endDate, List<EvaluationRules> EvaluationRuless) {
            using (var db = new NingBoServeContext())
            {
                List<ScoreReturn> srList = new List<ScoreReturn>();
                foreach (var a in ColSonList) {
                    var rules =await db.EvaluationRuless.Where(x => x.EvaluationRulesColumnId == a.EvaluationColumnId).ToListAsync();
                   
                    //如果结束日期是当年，需要排除当前时间所在季度数据                      
                    var firstDate =DateTime.Parse(DateTime.Now.AddMonths(0 - ((DateTime.Now.Month - 1) % 3)).AddDays(1 - DateTime.Now.Day).ToString("yyyy-MM-dd"));//本季度第一天； 
                    if (endDate > firstDate)
                    {
                        endDate = firstDate;
                    }
                    //获取符合时间范围的数据
                    var list = await db.SpecialProblems.Where(x => x.SpecialProblemTime >= startDate && x.SpecialProblemTime < endDate).ToListAsync();
                    //获取所有的区县名称
                    var areaNameList = db.AreaInfos.Select(x => new AreaScore
                    {
                        areaId = x.AreaInfoId,
                        areaName = x.AreaInfoName,
                        //score = a.EvaluationColumnScore,
                        score = 0,                       
                        maxScore =a.EvaluationColumnScore //最高分数(用于写逻辑时使用)
                    }).ToList();
                    //返回内容
                    ScoreReturn sr = new ScoreReturn();
                    sr.code = a.EvaluationColumnCode;//标识
                    sr.index = a.EvaluationColumnIndex;//序号
                    sr.AreaScores = areaNameList;
                    switch (a.EvaluationColumnIndex) {
                        case "1"://第一条                                                      
                            var data = startDate;
                            var dateIndex = 1;//时间序号，例 第个一季度，第一个月
                            while (data.AddDays(1) < endDate)
                            {
                                //各区县专项行动问题数统计
                                var listGroup = list.Where(x=> x.SpecialProblemAreaId!=null&&x.SpecialProblemTime>=data&&x.SpecialProblemTime<data.AddMonths(3)).GroupBy(x => x.SpecialProblemAreaId).Select(x => new AreaCount
                                {
                                    areaId = x.Key.Value,
                                    areaName = x.Select(x => x.SpecialProblemAreaName).FirstOrDefault(),
                                    count = x.Count()
                                }).ToList();
                                //获取该季度分数
                                if (listGroup.Count != 0)
                                {
                                    sr.AreaScores =await ChoiceDimension(EvaluationRuless, a.EvaluationColumnCalculationType, a.EvaluationColumnId, a.EvaluationColumnRankingOrder, listGroup, null, sr.AreaScores,dateIndex,"季度");
                                    
                                }
                                //sr.AreaScores = await RankingScore(a.EvaluationColumnId, a.EvaluationColumnRankingOrder, listGroup, sr.AreaScores);
                                data = data.AddMonths(3);//月份累加
                                dateIndex++;//时间序号累加
                            }
                            foreach (var aAreaScores in sr.AreaScores) {
                                if (!string.IsNullOrEmpty(aAreaScores.reason))
                                {
                                    aAreaScores.reason = a.EvaluationColumnColumn + "(" + aAreaScores.reason + ")";
                                }
                            }
                            break;
                        case "2"://第二条
                           data = startDate;
                            dateIndex = 1;//时间序号，例 第个一季度，第一个月
                            while (data.AddDays(1) < endDate)
                            {
                                //各区县专项行动问题数统计
                                var avglistGroup = list.Where(x => x.SpecialProblemAreaId != null && x.SpecialProblemTime>=data&&x.SpecialProblemTime<data.AddMonths(3)).GroupBy(x => x.SpecialProblemAreaId).Select(x => new AreaAvg
                                {
                                    areaId = x.Key.Value,
                                    areaName = x.Select(x => x.SpecialProblemAreaName).FirstOrDefault(),
                                    avg = decimal.Parse(x.Count().ToString()) / decimal.Parse(db.AreaInfos.Where(y => y.AreaInfoId == x.Key.Value).Select(x => x.AreaInfoPeople).FirstOrDefault().ToString())
                                }).ToList();
                                if (avglistGroup.Count != 0)
                                {
                                    var count = avglistGroup.Count();
                                    var sum = avglistGroup.Sum(x => (decimal)x.avg);
                                    var allavg = sum / decimal.Parse(count.ToString());//全市均值
                                    avglistGroup = avglistGroup.Where(x => x.avg < allavg).ToList();
                                    //获取该季度分数
                                    sr.AreaScores = await ChoiceDimension(EvaluationRuless, a.EvaluationColumnCalculationType, a.EvaluationColumnId, a.EvaluationColumnRankingOrder, null, avglistGroup, sr.AreaScores, dateIndex, "季度");
                                }
                                data = data.AddMonths(3);
                                dateIndex++;//时间序号累加
                            }
                            foreach (var aAreaScores in sr.AreaScores)
                            {
                                if (!string.IsNullOrEmpty(aAreaScores.reason))
                                {
                                    aAreaScores.reason = a.EvaluationColumnColumn + "(" + aAreaScores.reason + ")";
                                }
                            }
                            break;                           
                    }
                    srList.Add(sr);
                }
                return srList;
            }
            
        }
        /// <summary>
        /// 自动监控查处数
        /// </summary>
        /// <param name="ColSonList"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="EvaluationRuless"></param>
        /// <returns></returns>
        private async Task<object> GetAutoMonNum(List<EvaluationColumn> ColSonList, DateTime startDate, DateTime endDate, List<EvaluationRules> EvaluationRuless)
        {
            using (var db = new NingBoServeContext())
            {
                List<ScoreReturn> srList = new List<ScoreReturn>();
                //去除序号带-的数据
                foreach (var a in ColSonList.Where(x=>!x.EvaluationColumnIndex.Contains("-")).ToList())
                {
                    var rules = await db.EvaluationRuless.Where(x => x.EvaluationRulesColumnId == a.EvaluationColumnId).ToListAsync();
                    //如果结束日期是当年，需要排除当前时间所在季度数据                      
                    var firstDate =DateTime.Parse(DateTime.Now.AddMonths(0 - ((DateTime.Now.Month - 1) % 3)).AddDays(1 - DateTime.Now.Day).ToString("yyyy-MM-dd"));//本季度第一天； 
                    if (endDate > firstDate)
                    {
                        endDate = firstDate;
                    }
                    //获取符合时间范围的数据
                    var list = await db.AutoMonNums.Where(x => x.AutoMonNumTime >= startDate && x.AutoMonNumTime < endDate).Select(x=>new {
                        x.AutoMonNumAreaId,
                        x.AutoMonNumAreaName, 
                        x.AutoMonNumSiteNum,
                        x.AutoMonNumValidSiteNum,
                        x.AutoMonNumTime,
                        x.AutoMonNumManageNum,//超标督办件办理数
                        x.AutoMonNumOverHandleNum,//超标督办数
                        x.AutoMonNumEndNum,//超标督办办结数
                        x.AutoMonNumInspectNum,//超标报警现场检查数
                        x.AutoMonNumWarningNum,//自动监控超标报警数
                        x.AutoMonNumUnfinishedNum,//未完成数
                        x.AutoMonNumSeverityPartNum,//严重超标部督办数
                        x.AutoMonNumSeverityProvinceNum,//严重超标省督办数
                        x.AutoMonNumMonitoringNum,//视频监控异常数

                    }).ToListAsync();
                    //获取所有的区县名称
                    var areaNameList = db.AreaInfos.Select(x => new AreaScore
                    {
                        areaId = x.AreaInfoId,
                        areaName = x.AreaInfoName,
                        //score = a.EvaluationColumnScore,
                        score = 0,
                        maxScore = a.EvaluationColumnScore,
                    }).ToList();
                    //返回内容
                    ScoreReturn sr = new ScoreReturn();
                    sr.code = a.EvaluationColumnCode;//标识
                    sr.index = a.EvaluationColumnIndex;//序号
                    sr.AreaScores = areaNameList;
                    switch (a.EvaluationColumnIndex)
                    {
                        case "1":
                            
                                //获取第四级子类
                                var sonList = ColSonList.Where(x => x.EvaluationColumnParentId == a.EvaluationColumnId).ToList();
                            foreach (var asonL in sonList) {
                                switch (asonL.EvaluationColumnIndex) {
                                    case "1-1":
                                       
                                        var data = startDate;
                                        var dateIndex = 1;
                                        while (data.AddDays(1) < endDate)
                                        {
                                            //各区县传输有效率
                                            var avglistGroup = list.Where(x => x.AutoMonNumTime>=data&&x.AutoMonNumTime<data.AddMonths(3)&& x.AutoMonNumSiteNum.HasValue && x.AutoMonNumSiteNum != 0).GroupBy(x => x.AutoMonNumAreaId).Select(x => new AreaAvg
                                            {
                                                areaId = x.Key,
                                                areaName = x.Select(x => x.AutoMonNumAreaName).FirstOrDefault(),
                                                avg = decimal.Parse(x.Sum(y => y.AutoMonNumValidSiteNum).ToString()) / decimal.Parse(x.Sum(y => y.AutoMonNumSiteNum).ToString())                                             
                                            }).ToList();
                                            //获取该季度分数
                                            if (avglistGroup.Count != 0)
                                            {
                                                sr.AreaScores =await ChoiceDimension(EvaluationRuless, asonL.EvaluationColumnCalculationType, asonL.EvaluationColumnId, asonL.EvaluationColumnRankingOrder, null, avglistGroup, sr.AreaScores,dateIndex,"季度");
                                            }
                                            data = data.AddMonths(3);
                                            dateIndex++;
                                        }

                                        break;
                                    case "1-2":
                                       
                                        data = startDate;
                                        dateIndex = 1;
                                        while (data.AddDays(1) < endDate)
                                        {
                                            //超标督办率
                                           var avglistGroup = list.Where(x =>x.AutoMonNumTime>=data&&x.AutoMonNumTime<data.AddMonths(3)&&x.AutoMonNumOverHandleNum.HasValue && x.AutoMonNumOverHandleNum != 0).GroupBy(x => x.AutoMonNumAreaId).Select(x => new AreaAvg
                                            {
                                                areaId = x.Key,
                                                areaName = x.Select(x => x.AutoMonNumAreaName).FirstOrDefault(),
                                                avg = decimal.Parse(x.Sum(y => y.AutoMonNumManageNum).ToString()) / decimal.Parse(x.Sum(y => y.AutoMonNumOverHandleNum).ToString())
                                            }).ToList();
                                            //获取该季度分数
                                            if (avglistGroup.Count != 0)
                                            {
                                                sr.AreaScores = await ChoiceDimension(EvaluationRuless, asonL.EvaluationColumnCalculationType, asonL.EvaluationColumnId, asonL.EvaluationColumnRankingOrder, null, avglistGroup, sr.AreaScores, dateIndex, "季度");
                                            }
                                            dateIndex++;
                                            data = data.AddMonths(3);
                                        }

                                        break;
                                    case "1-3":

                                        data = startDate;
                                        dateIndex = 1;
                                        while (data.AddDays(1) < endDate)
                                        {
                                            //超标办结率
                                            var avglistGroup = list.Where(x =>x.AutoMonNumTime>=data&&x.AutoMonNumTime<data.AddMonths(3)&& x.AutoMonNumOverHandleNum.HasValue && x.AutoMonNumOverHandleNum != 0).GroupBy(x => x.AutoMonNumAreaId).Select(x => new AreaAvg
                                            {
                                                areaId = x.Key,
                                                areaName = x.Select(x => x.AutoMonNumAreaName).FirstOrDefault(),
                                                avg = decimal.Parse(x.Sum(y => y.AutoMonNumEndNum).ToString()) / decimal.Parse(x.Sum(y => y.AutoMonNumOverHandleNum).ToString())
                                            }).ToList();
                                            //获取该季度分数
                                            if (avglistGroup.Count != 0)
                                            {
                                                sr.AreaScores =await ChoiceDimension(EvaluationRuless, asonL.EvaluationColumnCalculationType, asonL.EvaluationColumnId, asonL.EvaluationColumnRankingOrder, null, avglistGroup, sr.AreaScores, dateIndex, "季度");
                                            }
                                            dateIndex++;
                                            data = data.AddMonths(3);
                                        }

                                        break;
                                }
                            }
                            foreach (var aAreaScores in sr.AreaScores)
                            {
                                if (!string.IsNullOrEmpty(aAreaScores.reason))
                                {
                                    aAreaScores.reason = a.EvaluationColumnColumn + "(" + aAreaScores.reason + ")";
                                }
                            }
                            break;
                        case "2":
                            //获取第四级子类
                            sonList = ColSonList.Where(x => x.EvaluationColumnParentId == a.EvaluationColumnId).ToList();
                            foreach (var asonL in sonList)
                            {
                                switch (asonL.EvaluationColumnIndex)
                                {
                                    case "2-1":
                                        //自动监控超标电子报警现场检查率
                                        var data2 = startDate;
                                        var dateIndex2 = 1;
                                        while (data2.AddDays(1) < endDate)
                                        {
                                            var avglistGroup = list.Where(x =>x.AutoMonNumTime>=data2&&x.AutoMonNumTime<data2.AddMonths(3)&& x.AutoMonNumWarningNum.HasValue && x.AutoMonNumWarningNum != 0).GroupBy(x => x.AutoMonNumAreaId).Select(x => new AreaAvg
                                            {
                                                areaId = x.Key,
                                                areaName = x.Select(x => x.AutoMonNumAreaName).FirstOrDefault(),
                                                avg = decimal.Parse(x.Sum(y => y.AutoMonNumInspectNum).ToString()) / decimal.Parse(x.Sum(y => y.AutoMonNumWarningNum).ToString())
                                            }).ToList();
                                            //获取该季度分数
                                            if (avglistGroup.Count != 0)
                                            {
                                                sr.AreaScores =await ChoiceDimension(EvaluationRuless, asonL.EvaluationColumnCalculationType, asonL.EvaluationColumnId, asonL.EvaluationColumnRankingOrder, null, avglistGroup, sr.AreaScores, dateIndex2, "季度");
                                            }
                                            dateIndex2++;
                                            data2 = data2.AddMonths(3);
                                        }
                                       
                                        break;
                                    case "2-2":
                                        data2 = startDate;
                                        dateIndex2 = 1;
                                        while (data2.AddDays(1) < endDate)
                                        {
                                            //获取未完成率
                                            var listGroup = list.Where(x=>x.AutoMonNumTime>=data2&&x.AutoMonNumTime<data2.AddMonths(3)).GroupBy(x => x.AutoMonNumAreaId).Select(x => new AreaCount
                                            {
                                                areaId = x.Key,
                                                areaName = x.Select(x => x.AutoMonNumAreaName).FirstOrDefault(),
                                                count = x.Sum(x => x.AutoMonNumUnfinishedNum)
                                            }).ToList();
                                            //获取该季度分数
                                            if (listGroup.Count != 0)
                                            {
                                                sr.AreaScores =await ChoiceDimension(EvaluationRuless, asonL.EvaluationColumnCalculationType, asonL.EvaluationColumnId, asonL.EvaluationColumnRankingOrder, listGroup, null, sr.AreaScores, dateIndex2, "季度");
                                            }
                                            dateIndex2++;
                                            data2 = data2.AddMonths(3);
                                        }
                                        
                                        break;
                                    case "2-3":
                                        data2 = startDate;
                                        dateIndex2 = 1;
                                        while (data2.AddDays(1) < endDate)
                                        {
                                            //获取未完成率
                                            var listGroup = list.Where(x=>x.AutoMonNumTime>=data2&&x.AutoMonNumTime<data2.AddMonths(3)).GroupBy(x => x.AutoMonNumAreaId).Select(x => new AreaCount
                                            {
                                                areaId = x.Key,
                                                areaName = x.Select(x => x.AutoMonNumAreaName).FirstOrDefault(),
                                                count = x.Sum(x => x.AutoMonNumSeverityProvinceNum) + x.Sum(x => x.AutoMonNumSeverityPartNum) * 2
                                            }).ToList();
                                            //获取该季度分数
                                            if (listGroup.Count != 0)
                                            {
                                                sr.AreaScores =await ChoiceDimension(EvaluationRuless, asonL.EvaluationColumnCalculationType, asonL.EvaluationColumnId, asonL.EvaluationColumnRankingOrder, listGroup, null, sr.AreaScores, dateIndex2, "季度");
                                            }
                                            dateIndex2++;
                                            data2 = data2.AddMonths(3);
                                        }
                                        
                                        break;
                                }
                            }
                            foreach (var aAreaScores in sr.AreaScores)
                            {
                                if (!string.IsNullOrEmpty(aAreaScores.reason))
                                {
                                    aAreaScores.reason = a.EvaluationColumnColumn + "(" + aAreaScores.reason + ")";
                                }
                            }
                            break;
                        case "3"://第三条
                            var data3 = startDate;
                            var dateIndex3 = 1;
                            while (data3.AddDays(1) < endDate)
                            {
                                //监控视频异常率
                                var avglistGroup2 = list.Where(x=>x.AutoMonNumTime>=data3&&x.AutoMonNumTime<data3.AddMonths(3)).GroupBy(x => x.AutoMonNumAreaId).Select(x => new AreaAvg
                                {
                                    areaId = x.Key,
                                    areaName = x.Select(x => x.AutoMonNumAreaName).FirstOrDefault(),
                                    avg = decimal.Parse(x.Sum(y => y.AutoMonNumMonitoringNum).ToString()) / decimal.Parse(x.Sum(y => y.AutoMonNumSiteNum).ToString())
                                }).ToList();
                                if (avglistGroup2.Count != 0)
                                {
                                    //var count = avglistGroup2.Count();
                                    //var sum = avglistGroup2.Sum(x => (decimal)x.avg);
                                    //var allavg = sum / decimal.Parse(count.ToString());//全市均值
                                    //avglistGroup2 = avglistGroup2.Where(x => x.avg < allavg).ToList();
                                    //获取该季度分数
                                    sr.AreaScores =await ChoiceDimension(EvaluationRuless, a.EvaluationColumnCalculationType, a.EvaluationColumnId, a.EvaluationColumnRankingOrder, null, avglistGroup2, sr.AreaScores, dateIndex3, "季度");
                                }
                                dateIndex3++;
                                data3 = data3.AddMonths(3);
                            }
                            foreach (var aAreaScores in sr.AreaScores)
                            {
                                if (!string.IsNullOrEmpty(aAreaScores.reason))
                                {
                                    aAreaScores.reason = a.EvaluationColumnColumn + "(" + aAreaScores.reason + ")";
                                }
                            }
                            break;
                    


                }
                    srList.Add(sr);
                }
                return srList;
            }
        }

        /// <summary>
        ///移交案件执行数
        /// </summary>
        /// <param name="ColSonList"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="EvaluationRuless"></param>
        /// <returns></returns>
        private async Task<object> GetTransferCase(List<EvaluationColumn> ColSonList, DateTime startDate, DateTime endDate, List<EvaluationRules> EvaluationRuless)
        {
            using (var db = new NingBoServeContext())
            {
                List<ScoreReturn> srList = new List<ScoreReturn>();
                //去除序号带-的数据
                foreach (var a in ColSonList.Where(x => !x.EvaluationColumnIndex.Contains("-")).ToList())
                {
                    var rules = await db.EvaluationRuless.Where(x => x.EvaluationRulesColumnId == a.EvaluationColumnId).ToListAsync();

                    //获取所有的区县名称
                    var areaNameList = db.AreaInfos.Select(x => new AreaScore
                    {
                        areaId = x.AreaInfoId,
                        areaName = x.AreaInfoName,
                        //score = a.EvaluationColumnScore
                        score=0
                    }).ToList();
                    //返回内容
                    ScoreReturn sr = new ScoreReturn();
                    sr.code = a.EvaluationColumnCode;//标识
                    sr.index = a.EvaluationColumnIndex;//序号
                    sr.AreaScores = areaNameList;
                    switch (a.EvaluationColumnIndex)
                    {
                        case "1":
                            //获取第四级子类
                            var sonList = ColSonList.Where(x => x.EvaluationColumnParentId == a.EvaluationColumnId).ToList();
                            foreach (var asonL in sonList)
                            {
                                switch (asonL.EvaluationColumnIndex)
                                {
                                    case "1-1":
                                      //暂无数据来源
                                        break;
                                    case "1-2":
                                       //暂无数据来源
                                        break;
                                   
                                }
                            }
                            break;                                           

                    }
                    srList.Add(sr);
                }
                return srList;
            }
        }

        /// <summary>
        ///交办问题整改数
        /// </summary>
        /// <param name="ColSonList"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="EvaluationRuless"></param>
        /// <returns></returns>
        private async Task<object> GetAssignedProblem(List<EvaluationColumn> ColSonList, DateTime startDate, DateTime endDate, List<EvaluationRules> EvaluationRuless)
        {
            using (var db = new NingBoServeContext())
            {
                List<ScoreReturn> srList = new List<ScoreReturn>();
                //去除序号带-的数据
                foreach (var a in ColSonList.Where(x => !x.EvaluationColumnIndex.Contains("-")).ToList())
                {
                    var rules = await db.EvaluationRuless.Where(x => x.EvaluationRulesColumnId == a.EvaluationColumnId).ToListAsync();

                    //获取所有的区县名称
                    var areaNameList = db.AreaInfos.Select(x => new AreaScore
                    {
                        areaId = x.AreaInfoId,
                        areaName = x.AreaInfoName,
                        //score = a.EvaluationColumnScore
                        score=0
                    }).ToList();
                    //返回内容
                    ScoreReturn sr = new ScoreReturn();
                    sr.code = a.EvaluationColumnCode;//标识
                    sr.index = a.EvaluationColumnIndex;//序号
                    sr.AreaScores = areaNameList;
                    switch (a.EvaluationColumnIndex)
                    {
                        case "1":
                           //暂无数据
                            break;

                    }
                    srList.Add(sr);
                }
                return srList;
            }
        }

        /// <summary>
        /// 违法纠正力度值
        /// </summary>
        /// <param name="ColSonList"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="EvaluationRuless"></param>
        /// <returns></returns>
        private async Task<object> GetLawEnforcement(List<EvaluationColumn> ColSonList, DateTime startDate, DateTime endDate, List<EvaluationRules> EvaluationRuless)
        {
            using (var db = new NingBoServeContext())
            {
                List<ScoreReturn> srList = new List<ScoreReturn>();
                foreach (var a in ColSonList)
                {
                    var rules = await db.EvaluationRuless.Where(x => x.EvaluationRulesColumnId == a.EvaluationColumnId).ToListAsync();

                    //获取所有的区县名称
                    var areaNameList = db.AreaInfos.Select(x => new AreaScore
                    {
                        areaId = x.AreaInfoId,
                        areaName = x.AreaInfoName,
                        //score = a.EvaluationColumnScore,
                        score=0,
                        maxScore=a.EvaluationColumnScore
                    }).ToList();
                    //返回内容
                    ScoreReturn sr = new ScoreReturn();
                    sr.code = a.EvaluationColumnCode;//标识
                    sr.index = a.EvaluationColumnIndex;//序号
                    sr.AreaScores = areaNameList;
                    switch (a.EvaluationColumnIndex)
                    {
                        case "1"://第一条                                                      
                            //如果结束日期是当年，需要排除当前时间所在月数据
                            var firstDate = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-01"));//本月初
                            if (endDate > firstDate)
                            {
                                endDate = firstDate;
                            }
                           
                                //该月份数量统计
                                var list1 = await db.LawEnforcements.Where(x => x.LawEnforcementTime >= startDate && x.LawEnforcementTime < endDate).ToListAsync();
                            var list2 = await db.LawEnforcements.Where(x => (x.LawEnforcementTime >= startDate.AddYears(-1) && x.LawEnforcementTime < endDate.AddYears(-1)) || (x.LawEnforcementTime >= startDate.AddYears(-2) && x.LawEnforcementTime < endDate.AddYears(-2)) || (x.LawEnforcementTime >= startDate.AddYears(-3) && x.LawEnforcementTime < endDate.AddYears(-3))).ToListAsync();
                            //没有前三年数据不扣分
                            var ishasvalue = list2.Where(x => x.LawEnforcementTime.Year == startDate.AddYears(-3).Year).FirstOrDefault();
                            if (ishasvalue != null)
                            {
                                var data2 = startDate;
                                var dateIndex = 1;
                                while (data2.AddDays(1) < endDate)
                                {
                                    var listGroup = list1.Where(x => x.LawEnforcementTime >= data2 && x.LawEnforcementTime < data2.AddMonths(1)).GroupBy(x => x.LawEnforcementAreaId).Select(x => new AreaCount
                                    {
                                        areaId = x.Key.Value,
                                        areaName = x.Select(y => y.LawEnforcementAreaName).FirstOrDefault(),
                                        count = x.Sum(y => y.LawEnforcementCasesNum)
                                    }).ToList();
                                    if (listGroup.Count() != 0)
                                    {
                                        //前三年平均                               
                                        var beforelistGroup = list2.Where(x => x.LawEnforcementTime.Month == data2.Month).GroupBy(x => x.LawEnforcementAreaId).Select(x => new AreaAvg
                                        {
                                            areaId = x.Key.Value,
                                            areaName = x.Select(y => y.LawEnforcementAreaName).FirstOrDefault(),
                                            avg = decimal.Parse(x.Sum(y => y.LawEnforcementCasesNum).ToString()) / 3
                                        }).ToList();
                                        List<AreaAvg> newListGroup = new List<AreaAvg>();
                                        foreach (var alg in listGroup)
                                        {
                                            AreaAvg aInfo = new AreaAvg();
                                            aInfo = beforelistGroup.Where(x => x.areaId == alg.areaId&&x.avg!=0).Select(x => new AreaAvg
                                            {
                                                areaId = x.areaId,
                                                areaName = x.areaName,
                                                avg = (decimal.Parse(alg.count.ToString()) - x.avg) / x.avg
                                            }).FirstOrDefault();
                                            if (aInfo != null)
                                            {
                                                newListGroup.Add(aInfo);
                                            }
                                        }
                                        //获取该月分数,计算公式特殊,不使用公共
                                        if (newListGroup.Count() > 0)
                                        {
                                            sr.AreaScores = await LawEnforcementLimitScoring(EvaluationRuless, a.EvaluationColumnId, a.EvaluationColumnRankingOrder, newListGroup, areaNameList, dateIndex, "月份", a.EvaluationColumnColumn);
                                        }
                                    }
                                    dateIndex++;
                                    data2 = data2.AddMonths(1);
                                }
                                foreach (var aAreaScores in sr.AreaScores)
                                {
                                    if (!string.IsNullOrEmpty(aAreaScores.reason))
                                    {
                                        aAreaScores.reason = a.EvaluationColumnColumn + "(" + aAreaScores.reason + ")";
                                    }
                                }
                            }
                            //sr.AreaScores = await RankingScore(a.EvaluationColumnId, a.EvaluationColumnRankingOrder, listGroup, sr.AreaScores);
                            break;
                        case "2"://第二条
                                 //如果结束日期是当年，需要排除当前时间所在月数据
                            firstDate = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-01"));//本月初
                            if (endDate > firstDate)
                            {
                                endDate = firstDate;
                            }


                            list1 = await db.LawEnforcements.Where(x => x.LawEnforcementTime >= startDate && x.LawEnforcementTime < endDate).ToListAsync();
                           var data = startDate;
                            var dateIndex1 = 1;
                            while (data.AddDays(1) < endDate)
                            {
                                //人均案件数
                                var avglistGroup = list1.Where(x=>x.LawEnforcementTime>=data&&x.LawEnforcementTime<data.AddMonths(1)).GroupBy(x => x.LawEnforcementAreaId).Select(x => new AreaAvg
                                {
                                    areaId = x.Key.Value,
                                    areaName = x.Select(x => x.LawEnforcementAreaName).FirstOrDefault(),
                                    avg = decimal.Parse(x.Sum(y => y.LawEnforcementCasesNum).ToString()) / decimal.Parse(db.AreaInfos.Where(y => y.AreaInfoId == x.Key.Value).Select(x => x.AreaInfoPeople).FirstOrDefault().ToString())
                                }).ToList();
                                if (avglistGroup.Count != 0)
                                {
                                    var count = avglistGroup.Count();
                                    var sum = avglistGroup.Sum(x => (decimal)x.avg);
                                    var allavg = sum / decimal.Parse(count.ToString());//全市均值

                                    //将小于均值的改成数量计分类型，count设置为1，按评分规则扣一次分数即可
                                    var listGroup = avglistGroup.Where(x => x.avg < allavg).Select(x => new AreaCount
                                    {
                                        areaId = x.areaId,
                                        areaName = x.areaName,
                                        count = 1
                                    }).ToList();
                                    //获取该月人均案件数分数
                                    sr.AreaScores =await ChoiceDimension(EvaluationRuless, a.EvaluationColumnCalculationType, a.EvaluationColumnId, a.EvaluationColumnRankingOrder, listGroup, null, sr.AreaScores, dateIndex1, "月份");
                                }
                                //人均处罚金额
                                avglistGroup = list1.Where(x => x.LawEnforcementTime >= data && x.LawEnforcementTime < data.AddMonths(1)).GroupBy(x => x.LawEnforcementAreaId).Select(x => new AreaAvg
                                {
                                    areaId = x.Key.Value,
                                    areaName = x.Select(x => x.LawEnforcementAreaName).FirstOrDefault(),
                                    avg = decimal.Parse(x.Sum(y => y.LawEnforcementAmount).ToString()) / decimal.Parse(db.AreaInfos.Where(y => y.AreaInfoId == x.Key.Value).Select(x => x.AreaInfoPeople).FirstOrDefault().ToString())
                                }).ToList();
                                if (avglistGroup.Count != 0)
                                {
                                    var count = avglistGroup.Count();
                                    var sum = avglistGroup.Sum(x => (decimal)x.avg);
                                    var allavg = sum / decimal.Parse(count.ToString());//全市均值
                                    //将小于均值的改成数量计分类型，count设置为1，按评分规则扣一次分数即可
                                    var listGroup = avglistGroup.Where(x => x.avg < allavg).Select(x => new AreaCount
                                    {
                                        areaId = x.areaId,
                                        areaName = x.areaName,
                                        count = 1
                                    }).ToList();
                                    //获取该月人均处罚额分数
                                    sr.AreaScores =await ChoiceDimension(EvaluationRuless, a.EvaluationColumnCalculationType, a.EvaluationColumnId, a.EvaluationColumnRankingOrder, listGroup, null, sr.AreaScores, dateIndex1, "月份");
                                }
                                dateIndex1++;
                                data = data.AddMonths(1);
                            }
                            foreach (var aAreaScores in sr.AreaScores)
                            {
                                if (!string.IsNullOrEmpty(aAreaScores.reason))
                                {
                                    aAreaScores.reason = a.EvaluationColumnColumn + "(" + aAreaScores.reason + ")";
                                }
                            }
                            break;
                    }
                    srList.Add(sr);
                }
                return srList;
            }

        }
        /// <summary>
        /// 五类案件查处值
        /// </summary>
        /// <param name="ColSonList"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="EvaluationRuless"></param>
        /// <returns></returns>
        private async Task<object> GetMilieuPunish(List<EvaluationColumn> ColSonList, DateTime startDate, DateTime endDate, List<EvaluationRules> EvaluationRuless)
        {
            using (var db = new NingBoServeContext())
            {
                List<ScoreReturn> srList = new List<ScoreReturn>();
                foreach (var a in ColSonList)
                {
                    var rules = await db.EvaluationRuless.Where(x => x.EvaluationRulesColumnId == a.EvaluationColumnId).ToListAsync();
                    //如果结束日期是当年，需要排除当前时间所在季度数据                      
                    //var firstDate = DateTime.Now.AddMonths(0 - ((DateTime.Now.Month - 1) % 3)).AddDays(1 - DateTime.Now.Day);//本季度第一天； 
                    //获取实时数据，当结束时间大于今天时，默认为今天
                    if (endDate > DateTime.Now)
                    {
                        endDate = DateTime.Now;
                    }
                    var list = await db.MilieuPunishes.Where(x => x.MilieuPunishTime >= startDate && x.MilieuPunishTime < endDate && x.MilieuPunishCaseType != -1).Select(x => new
                    {
                        x.MilieuPunishAreaId,
                        x.MilieuPunishAreaName,
                    }).ToListAsync();
                    //获取所有的区县名称
                    var areaNameList = db.AreaInfos.Select(x => new AreaScore
                    {
                        areaId = x.AreaInfoId,
                        areaName = x.AreaInfoName,
                        //score = a.EvaluationColumnScore
                        score=0
                    }).ToList();
                    //返回内容
                    ScoreReturn sr = new ScoreReturn();
                    sr.code = a.EvaluationColumnCode;//标识
                    sr.index = a.EvaluationColumnIndex;//序号
                    sr.AreaScores = areaNameList;
                    switch (a.EvaluationColumnIndex)
                    {
                        case "1"://第一条                                                      
                            var listGroup = list.GroupBy(x => x.MilieuPunishAreaId).Select(x => new AreaAvg
                            {
                                areaId = x.Key.Value,
                                areaName = x.Select(y => y.MilieuPunishAreaName).FirstOrDefault(),
                                avg = x.Count()/ decimal.Parse(db.AreaInfos.Where(y => y.AreaInfoId == x.Key.Value).Select(x => x.AreaInfoPeople).FirstOrDefault().ToString())
                            }).ToList();
                            //前一年人
                            var list2 = await db.MilieuPunishes.Where(x => (x.MilieuPunishTime >= startDate.AddYears(-1) && x.MilieuPunishTime < endDate.AddYears(-1)) ).ToListAsync();
                            var beforelistGroup = list2.GroupBy(x => x.MilieuPunishAreaId).Select(x => new AreaAvg
                            {
                                areaId = x.Key.Value,
                                areaName = x.Select(y => y.MilieuPunishAreaName).FirstOrDefault(),
                                avg = x.Count() / decimal.Parse(db.AreaInfos.Where(y => y.AreaInfoId == x.Key.Value).Select(x => x.AreaInfoPeople).FirstOrDefault().ToString())
                            }).ToList();                         
                            foreach (var alg in listGroup)
                            {
                                AreaAvg aInfo = new AreaAvg();
                                aInfo = beforelistGroup.Where(x => x.areaId == alg.areaId).FirstOrDefault();
                                if (aInfo != null)
                                {
                                    //增加量
                                    var zjl = (alg.avg - aInfo.avg) / aInfo.avg;
                                    var standard = "0.1";
                                    //获取增加多少就不扣分
                                    if (!string.IsNullOrEmpty(a.EvaluationColumnCalculation))
                                    {
                                        standard = a.EvaluationColumnCalculation;
                                    }
                                    if (zjl >= decimal.Parse(standard))
                                    {
                                        alg.extend = 2;
                                    }
                                }
                               
                            }
                            //获取分数
                            if (listGroup.Count != 0)
                            {
                                sr.AreaScores =await ChoiceDimension(EvaluationRuless, a.EvaluationColumnCalculationType, a.EvaluationColumnId, a.EvaluationColumnRankingOrder, null, listGroup, sr.AreaScores, null, "当年");
                            }
                            foreach (var aAreaScores in sr.AreaScores)
                            {
                                if (!string.IsNullOrEmpty(aAreaScores.reason))
                                {
                                    aAreaScores.reason = a.EvaluationColumnColumn + "(" + aAreaScores.reason + ")";
                                }
                            }
                            break;
                    }
                    srList.Add(sr);
                }
                return srList;
            }

        }

        /// <summary>
        ///典型案例评估值
        /// </summary>
        /// <param name="ColSonList"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="EvaluationRuless"></param>
        /// <returns></returns>
        private async Task<object> GetTypicalCase(List<EvaluationColumn> ColSonList, DateTime startDate, DateTime endDate, List<EvaluationRules> EvaluationRuless)
        {
            using (var db = new NingBoServeContext())
            {
                List<ScoreReturn> srList = new List<ScoreReturn>();
                //去除序号带-的数据
                foreach (var a in ColSonList.Where(x => !x.EvaluationColumnIndex.Contains("-")).ToList())
                {
                    var rules = await db.EvaluationRuless.Where(x => x.EvaluationRulesColumnId == a.EvaluationColumnId).ToListAsync();

                    //获取所有的区县名称
                    var areaNameList = db.AreaInfos.Select(x => new AreaScore
                    {
                        areaId = x.AreaInfoId,
                        areaName = x.AreaInfoName,
                        //score = a.EvaluationColumnScore
                        score=0
                    }).ToList();
                    //返回内容
                    ScoreReturn sr = new ScoreReturn();
                    sr.code = a.EvaluationColumnCode;//标识
                    sr.index = a.EvaluationColumnIndex;//序号
                    sr.AreaScores = areaNameList;
                    switch (a.EvaluationColumnIndex)
                    {
                        case "1":
                            //暂无数据
                            break;

                    }
                    srList.Add(sr);
                }
                return srList;
            }
        }
        /// <summary>
        /// 执法信息化应用评估值
        /// </summary>
        /// <param name="ColSonList"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="EvaluationRuless"></param>
        /// <returns></returns>
        private async Task<object> GetCaseEntry(List<EvaluationColumn> ColSonList, DateTime startDate, DateTime endDate, List<EvaluationRules> EvaluationRuless)
        {
            using (var db = new NingBoServeContext())
            {
                var oldEndDate = endDate;
                List<ScoreReturn> srList = new List<ScoreReturn>();
                foreach (var a in ColSonList)
                {
                    var rules = await db.EvaluationRuless.Where(x => x.EvaluationRulesColumnId == a.EvaluationColumnId).ToListAsync();
                    //如果结束日期是当年，需要排除当前时间所在季度数据                      
                    var firstDate= DateTime.Parse(DateTime.Now.ToString("yyyy-MM-01"));//本月初
                    if (endDate > firstDate)
                    {
                        endDate = firstDate;
                    }
                    var list = await db.CaseEntries.Where(x => x.CaseEntryTime >= startDate && x.CaseEntryTime < endDate).Select(x => new
                    {
                        x.CaseEntryAreaId,
                        x.CaseEntryAreaName,
                        x.CaseEntryTime,
                        x.CaseEntryReportPerCapita, //人均上报条数
                        x.CaseEntryQuestionsProportion,//问题占比
                        x.CaseEntryActiveRate,//活跃率
                    }).ToListAsync();
                    //获取所有的区县名称
                    var areaNameList = db.AreaInfos.Select(x => new AreaScore
                    {
                        areaId = x.AreaInfoId,
                        areaName = x.AreaInfoName,
                        //score = a.EvaluationColumnScore,
                        maxScore= a.EvaluationColumnScore
                    }).ToList();
                    //返回内容
                    ScoreReturn sr = new ScoreReturn();
                    sr.code = a.EvaluationColumnCode;//标识
                    sr.index = a.EvaluationColumnIndex;//序号
                    sr.AreaScores = areaNameList;
                    switch (a.EvaluationColumnIndex)
                    {
                        case "1"://第一条                                                      
                            var data = startDate;
                            var dateIndex = 1;
                            while (data.AddDays(1) < endDate)
                            {
                                var listGroup = list.Where(x=>x.CaseEntryAreaId!=null&& x.CaseEntryTime >= data && x.CaseEntryTime < data.AddMonths(1)).GroupBy(x => x.CaseEntryAreaId).Select(x => new AreaAvg
                                {
                                    areaId = x.Key.Value,
                                    areaName = x.Select(y => y.CaseEntryAreaName).FirstOrDefault(),
                                    avg =decimal.Parse(x.Sum(x=>x.CaseEntryReportPerCapita).ToString())/decimal.Parse(x.Count().ToString()),
                                    extend=3
                                }).ToList();

                                //获取分数
                                if (listGroup.Count != 0)
                                {
                                    sr.AreaScores =await ChoiceDimension(EvaluationRuless, a.EvaluationColumnCalculationType, a.EvaluationColumnId, a.EvaluationColumnRankingOrder, null, listGroup, sr.AreaScores, dateIndex, "月份");
                                }
                                dateIndex++;
                                data =data.AddMonths(1);
                            }
                            foreach (var aAreaScores in sr.AreaScores)
                            {
                                if (!string.IsNullOrEmpty(aAreaScores.reason))
                                {
                                    aAreaScores.reason = a.EvaluationColumnColumn + "(" + aAreaScores.reason + ")";
                                }
                            }
                            break;
                        case "2"://第二条                                                      
                             data = startDate;
                            dateIndex = 1;
                            while (data.AddDays(1) < endDate)
                            {
                                var listGroup = list.Where(x => x.CaseEntryAreaId != null && x.CaseEntryTime >= data && x.CaseEntryTime < data.AddMonths(1)).GroupBy(x => x.CaseEntryAreaId).Select(x => new AreaAvg
                                {
                                    areaId = x.Key.Value,
                                    areaName = x.Select(y => y.CaseEntryAreaName).FirstOrDefault(),
                                    avg = decimal.Parse(x.Sum(x => x.CaseEntryQuestionsProportion).ToString()) / decimal.Parse(x.Count().ToString()),
                                    extend = 3
                                }).ToList();

                                //获取分数
                                if (listGroup.Count != 0)
                                {
                                    sr.AreaScores =await ChoiceDimension(EvaluationRuless, a.EvaluationColumnCalculationType, a.EvaluationColumnId, a.EvaluationColumnRankingOrder, null, listGroup, sr.AreaScores, dateIndex, "月份");
                                }
                                dateIndex++;
                                data = data.AddMonths(1);
                            }
                            foreach (var aAreaScores in sr.AreaScores)
                            {
                                if (!string.IsNullOrEmpty(aAreaScores.reason))
                                {
                                    aAreaScores.reason = a.EvaluationColumnColumn + "(" + aAreaScores.reason + ")";
                                }
                            }
                            break;
                        case "3"://第三条                                                      
                            data = startDate;
                            //筛选日期为当年，不计算评分，该评分为年度
                            if (startDate.Year != DateTime.Now.Year)
                            {
                                //判断筛选的日期是否为一年
                                var sp = oldEndDate.Subtract(data);
                                if (sp.Days >= 365)
                                {
                                    var listGroup = list.Where(x=> x.CaseEntryAreaId != null).GroupBy(x => x.CaseEntryAreaId).Select(x => new AreaAvg
                                    {
                                        areaId = x.Key.Value,
                                        areaName = x.Select(y => y.CaseEntryAreaName).FirstOrDefault(),
                                        avg =decimal.Parse(x.Sum(y=>y.CaseEntryActiveRate??0).ToString()),
                                        extend = 3
                                    }).ToList();

                                    //获取分数
                                    if (listGroup.Count != 0)
                                    {
                                        sr.AreaScores =await ChoiceDimension(EvaluationRuless, a.EvaluationColumnCalculationType, a.EvaluationColumnId, a.EvaluationColumnRankingOrder, null, listGroup, sr.AreaScores, null, "当年");
                                    }
                                }
                                foreach (var aAreaScores in sr.AreaScores)
                                {
                                    if (!string.IsNullOrEmpty(aAreaScores.reason))
                                    {
                                        aAreaScores.reason = a.EvaluationColumnColumn + "(" + aAreaScores.reason + ")";
                                    }
                                }
                            }
                            break;
                        case "4"://第四条                                                      
                            //暂无数据
                            break;
                    }
                    srList.Add(sr);
                }
                return srList;
            }

        }

        /// <summary>
        ///曝光或挂牌督办问题数
        /// </summary>
        /// <param name="ColSonList"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="EvaluationRuless"></param>
        /// <returns></returns>
        private async Task<object> GetTheExposure(List<EvaluationColumn> ColSonList, DateTime startDate, DateTime endDate, List<EvaluationRules> EvaluationRuless)
        {
            using (var db = new NingBoServeContext())
            {
                var oldEndDate = endDate;
                List<ScoreReturn> srList = new List<ScoreReturn>();
                foreach (var a in ColSonList)
                {
                    var rules = await db.EvaluationRuless.Where(x => x.EvaluationRulesColumnId == a.EvaluationColumnId).ToListAsync();
                    //如果结束日期是当年，需要排除当前时间所在季度数据                      
                    var firstDate = DateTime.Parse(DateTime.Now.ToString("yyyy-MM-01"));//本月初
                    if (endDate > firstDate)
                    {
                        endDate = firstDate;
                    }
                    var list = await db.TheExposures.Where(x => x.TheExposureTime >= startDate && x.TheExposureTime < endDate).ToListAsync();
                    //获取所有的区县名称
                    var areaNameList = db.AreaInfos.Select(x => new AreaScore
                    {
                        areaId = x.AreaInfoId,
                        areaName = x.AreaInfoName,
                        //score = a.EvaluationColumnScore
                    }).ToList();
                    //返回内容
                    ScoreReturn sr = new ScoreReturn();
                    sr.code = a.EvaluationColumnCode;//标识
                    sr.index = a.EvaluationColumnIndex;//序号
                    sr.AreaScores = areaNameList;
                    switch (a.EvaluationColumnIndex)
                    {
                      
                        case "1"://第三条                                                      
                            var data = startDate;
                            //筛选日期为当年，不计算评分，该评分为年度
                            if (startDate.Year != DateTime.Now.Year)
                            {
                                //判断筛选的日期是否为一年
                                var sp = oldEndDate.Subtract(data);
                                if (sp.Days >= 365)
                                {
                                    List<AreaAvg> newList = new List<AreaAvg>();
                                    foreach (var al in list) {
                                        AreaAvg newAvg = new AreaAvg();
                                        newAvg.areaId = al.TheExposureAreaId;
                                        newAvg.areaName = al.TheExposureAreaName;                                      
                                        switch (al.TheExposureType) {
                                            case 1:
                                                newAvg.avg = 3;                                             
                                                break;
                                            case 2:
                                                newAvg.avg = 2;
                                                break;
                                            case 3:
                                                newAvg.avg = 3;
                                                break;
                                            case 4:
                                                newAvg.avg = 2;
                                                break;
                                            case 5:
                                                newAvg.avg = 1;
                                                break;
                                        }
                                        //将Type替换成扣分分值
                                        if (al.TheExposureIsFinish == 1)
                                        {
                                            newAvg.avg = decimal.Parse(al.TheExposureType.ToString()) / 2;
                                        }
                                        if (al.TheExposureIsInitiative == 1)
                                        {
                                            newAvg.avg = 0;
                                        }
                                        newList.Add(newAvg);
                                    }

                                    var listGroup = newList.GroupBy(x => x.areaId).Select(x => new AreaAvg
                                    {
                                        areaId = x.Key,
                                        areaName = x.Select(y => y.areaName).FirstOrDefault(),
                                        avg = x.Sum(x=>x.avg)                                     
                                    }).ToList();

                                    //获取分数
                                    if (listGroup.Count != 0)
                                    {
                                        sr.AreaScores =await ChoiceDimension(EvaluationRuless, a.EvaluationColumnCalculationType, a.EvaluationColumnId, a.EvaluationColumnRankingOrder, null, listGroup, sr.AreaScores,null,"当年");
                                    }
                                }
                            }
                            break;
                  
                    }
                    srList.Add(sr);
                }
                return srList;
            }

        }


        /// <summary>
        /// "双随机"专项稽查评估值
        /// </summary>
        /// <param name="ColSonList"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="EvaluationRuless"></param>
        /// <returns></returns>
        private async Task<object> GetDoubleRandom(List<EvaluationColumn> ColSonList, DateTime startDate, DateTime endDate, List<EvaluationRules> EvaluationRuless)
        {
            using (var db = new NingBoServeContext())
            {
                List<ScoreReturn> srList = new List<ScoreReturn>();
                foreach (var a in ColSonList)
                {
                    var rules = await db.EvaluationRuless.Where(x => x.EvaluationRulesColumnId == a.EvaluationColumnId).ToListAsync();
                    //如果结束日期是当年，需要排除当前时间所在季度数据                      
                    var firstDate =DateTime.Parse(DateTime.Now.AddMonths(0 - ((DateTime.Now.Month - 1) % 6)).AddDays(1 - DateTime.Now.Day).ToString("yyyy-MM-dd"));//半年来第一天； 

                    var list = await db.Evaluates.Where(x => x.EvaluateTime >= startDate && x.EvaluateTime <endDate&&x.EvaluateTitle==0).ToListAsync();
                    //获取所有的区县名称
                    var areaNameList = db.AreaInfos.Select(x => new AreaScore
                    {
                        areaId = x.AreaInfoId,
                        areaName = x.AreaInfoName,
                        score = 0,
                        maxScore=a.EvaluationColumnScore
                    }).ToList();
                    //返回内容
                    ScoreReturn sr = new ScoreReturn();
                    sr.code = a.EvaluationColumnCode;//标识
                    sr.index = a.EvaluationColumnIndex;//序号
                    sr.AreaScores = areaNameList;
                    switch (a.EvaluationColumnIndex)
                    {
                        case "1"://第一条                                                      
                            var listGroup = list.GroupBy(x => x.EvaluateAreaId).Select(x => new AreaAvg
                            {
                                areaId = x.Key.Value,
                                areaName = x.Select(y => y.EvaluateAreaName).FirstOrDefault(),
                                avg = decimal.Parse(x.Sum(y => y.EvaluateReal).ToString()),
                                reason = x.Select(y => y.EvaluateReason).FirstOrDefault()
                            }).ToList();
                            //获取分数
                            if (listGroup.Count != 0)
                            {
                                sr.AreaScores =await ChoiceDimension(EvaluationRuless, a.EvaluationColumnCalculationType, a.EvaluationColumnId, a.EvaluationColumnRankingOrder, null, listGroup, sr.AreaScores);
                            }
                            
                            break;
                    }
                    srList.Add(sr);
                }
                return srList;
            }
        }

        /// <summary>
        /// 案卷稽查发现问题数
        /// </summary>
        /// <param name="ColSonList"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="EvaluationRuless"></param>
        /// <returns></returns>
        private async Task<object> GetBooksChecking(List<EvaluationColumn> ColSonList, DateTime startDate, DateTime endDate, List<EvaluationRules> EvaluationRuless)
        {
            using (var db = new NingBoServeContext())
            {
                List<ScoreReturn> srList = new List<ScoreReturn>();
                foreach (var a in ColSonList)
                {
                    var rules = await db.EvaluationRuless.Where(x => x.EvaluationRulesColumnId == a.EvaluationColumnId).ToListAsync();
                    //如果结束日期是当年，需要排除当前时间所在季度数据                      
                    var firstDate = DateTime.Parse(DateTime.Now.AddMonths(0 - ((DateTime.Now.Month - 1) % 6)).AddDays(1 - DateTime.Now.Day).ToString("yyyy-MM-dd"));//半年来第一天； 

                    var list = await db.Evaluates.Where(x => x.EvaluateTime >= startDate && x.EvaluateTime < endDate && x.EvaluateTitle == 1).ToListAsync();
                    //获取所有的区县名称
                    var areaNameList = db.AreaInfos.Select(x => new AreaScore
                    {
                        areaId = x.AreaInfoId,
                        areaName = x.AreaInfoName,                       
                        score = 0,
                        maxScore = a.EvaluationColumnScore
                    }).ToList();
                    //返回内容
                    ScoreReturn sr = new ScoreReturn();
                    sr.code = a.EvaluationColumnCode;//标识
                    sr.index = a.EvaluationColumnIndex;//序号
                    sr.AreaScores = areaNameList;
                    switch (a.EvaluationColumnIndex)
                    {
                        case "1"://第一条                                                      
                            var listGroup = list.GroupBy(x => x.EvaluateAreaId).Select(x => new AreaAvg
                            {
                                areaId = x.Key.Value,
                                areaName = x.Select(y => y.EvaluateAreaName).FirstOrDefault(),
                                avg = decimal.Parse(x.Sum(y => y.EvaluateReal).ToString()),
                                reason = x.Select(y => y.EvaluateReason).FirstOrDefault()
                            }).ToList();
                            //获取分数
                            if (listGroup.Count != 0)
                            {
                                sr.AreaScores =await ChoiceDimension(EvaluationRuless, a.EvaluationColumnCalculationType, a.EvaluationColumnId, a.EvaluationColumnRankingOrder, null, listGroup, sr.AreaScores);
                            }
                            break;
                    }
                    srList.Add(sr);
                }
                return srList;
            }
        }

        /// <summary>
        /// 信访质效管理值
        /// </summary>
        /// <param name="ColSonList"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="EvaluationRuless"></param>
        /// <returns></returns>
        private async Task<object> GetPetition(List<EvaluationColumn> ColSonList, DateTime startDate, DateTime endDate, List<EvaluationRules> EvaluationRuless)
        {
            using (var db = new NingBoServeContext())
            {
                List<ScoreReturn> srList = new List<ScoreReturn>();
                foreach (var a in ColSonList)
                {
                    var rules = await db.EvaluationRuless.Where(x => x.EvaluationRulesColumnId == a.EvaluationColumnId).ToListAsync();

                    //如果结束日期是当年，需要排除当前时间所在季度数据                      
                    var firstDate = DateTime.Parse(DateTime.Now.AddMonths(0 - ((DateTime.Now.Month - 1) % 3)).AddDays(1 - DateTime.Now.Day).ToString("yyyy-MM-dd"));//本季度第一天； 
                    if (endDate > firstDate)
                    {
                        endDate = firstDate;
                    }
                    //获取符合时间范围的数据
                    var list = await db.Petitions.Where(x => x.PetitionTime >= startDate && x.PetitionTime < endDate).ToListAsync();
                   
                    //获取所有的区县名称
                    var areaNameList = db.AreaInfos.Select(x => new AreaScore
                    {
                        areaId = x.AreaInfoId,
                        areaName = x.AreaInfoName,
                        //score = a.EvaluationColumnScore
                    }).ToList();
                    //返回内容
                    ScoreReturn sr = new ScoreReturn();
                    sr.code = a.EvaluationColumnCode;//标识
                    sr.index = a.EvaluationColumnIndex;//序号
                    sr.AreaScores = areaNameList;
                    switch (a.EvaluationColumnIndex)
                    {
                        case "1"://第一条
                            //前3年数据
                            var list2 = await db.Petitions.Where(x => (x.PetitionTime >= startDate.AddYears(-1) && x.PetitionTime < endDate.AddYears(-1)) || (x.PetitionTime >= startDate.AddYears(-2) && x.PetitionTime < endDate.AddYears(-2)) || (x.PetitionTime >= startDate.AddYears(-3) && x.PetitionTime < endDate.AddYears(-3))).ToListAsync();
                            //如果前三年数据不足3年则不计算扣分
                            var ishasvalue = list2.Where(x => x.PetitionTime.Year == startDate.AddYears(-3).Year).FirstOrDefault();
                            if (ishasvalue != null)
                            {
                                var data = startDate;
                                var dateIndex = 1;
                                while (data.AddDays(1) < endDate)
                                {
                                    //选择日期信访总量
                                    var listGroup = list.Where(x => x.PetitionTime >= data && x.PetitionTime < data.AddMonths(3)).GroupBy(x => x.PetitionAreaId).Select(x => new AreaCount
                                    {
                                        areaId = x.Key.Value,
                                        areaName = x.Select(x => x.PetitionAreaName).FirstOrDefault(),
                                        count = x.Sum(y => y.PetitionTotal)
                                    }).ToList();
                                    //前三年信访总量
                                    var beforeListGroup = list2.Where(x => x.PetitionTime.Month >= data.Month && x.PetitionTime.Month < data.AddMonths(3).Month).GroupBy(x => x.PetitionAreaId).Select(x => new AreaAvg
                                    {
                                        areaId = x.Key.Value,
                                        areaName = x.Select(x => x.PetitionAreaName).FirstOrDefault(),
                                        avg = x.Sum(y => y.PetitionTotal) / 3
                                    }).ToList();
                                    foreach (var alg in listGroup) {
                                        var beforeInfo = beforeListGroup.Where(x => x.areaId == alg.areaId && decimal.Parse(alg.count.ToString()) >(x.avg ?? 0)).FirstOrDefault();
                                        if (beforeInfo != null)
                                        {
                                            alg.count = 1;
                                        }
                                        else {
                                            alg.count = 0;
                                        }
                                    }
                                    //获取该季度分数
                                    if (listGroup.Count != 0)
                                    {
                                        sr.AreaScores =await ChoiceDimension(EvaluationRuless, a.EvaluationColumnCalculationType, a.EvaluationColumnId, a.EvaluationColumnRankingOrder, listGroup, null, sr.AreaScores, dateIndex, "季度");
                                    }
                                    //sr.AreaScores = await RankingScore(a.EvaluationColumnId, a.EvaluationColumnRankingOrder, listGroup, sr.AreaScores);
                                    dateIndex++;
                                    data = data.AddMonths(3);
                                }
                                foreach (var aAreaScores in sr.AreaScores)
                                {
                                    if (!string.IsNullOrEmpty(aAreaScores.reason))
                                    {
                                        aAreaScores.reason = a.EvaluationColumnColumn + "(" + aAreaScores.reason + ")";
                                    }
                                }
                            }
                            break;
                        case "2"://第二条
                            list2 = await db.Petitions.Where(x => (x.PetitionTime >= startDate.AddYears(-1) && x.PetitionTime < endDate.AddYears(-1)) || (x.PetitionTime >= startDate.AddYears(-2) && x.PetitionTime < endDate.AddYears(-2)) || (x.PetitionTime >= startDate.AddYears(-3) && x.PetitionTime < endDate.AddYears(-3))).ToListAsync();
                            //如果前三年数据不足3年则不计算扣分
                            ishasvalue = list2.Where(x => x.PetitionTime.Year == startDate.AddYears(-3).Year).FirstOrDefault();
                            if (ishasvalue != null)
                            {
                                var data2 = startDate;
                                var dateIndex = 1;
                                while (data2.AddDays(1) < endDate)
                                {
                                    //选择日期重复信访总量
                                    var listGroup = list.Where(x => x.PetitionTime >= data2 && x.PetitionTime < data2.AddMonths(3)).GroupBy(x => x.PetitionAreaId).Select(x => new AreaCount
                                    {
                                        areaId = x.Key.Value,
                                        areaName = x.Select(x => x.PetitionAreaName).FirstOrDefault(),
                                        count = x.Sum(y => y.PetitionRepeat)
                                    }).ToList();
                                    //前三年重复信访总量
                                    var beforeListGroup = list2.Where(x => x.PetitionTime.Month >= data2.Month && x.PetitionTime.Month < data2.AddMonths(3).Month).GroupBy(x => x.PetitionAreaId).Select(x => new AreaAvg
                                    {
                                        areaId = x.Key.Value,
                                        areaName = x.Select(x => x.PetitionAreaName).FirstOrDefault(),
                                        avg = x.Sum(y => y.PetitionRepeat) / 3
                                    }).ToList();
                                    foreach (var alg in listGroup)
                                    {
                                        var beforeInfo = beforeListGroup.Where(x => x.areaId == alg.areaId && decimal.Parse(alg.count.ToString()) > (x.avg ?? 0)).FirstOrDefault();
                                        if (beforeInfo != null)
                                        {
                                            alg.count = 1;
                                        }
                                        else
                                        {
                                            alg.count = 0;
                                        }
                                    }
                                    //获取该季度分数
                                    if (listGroup.Count != 0)
                                    {
                                        sr.AreaScores =await ChoiceDimension(EvaluationRuless, a.EvaluationColumnCalculationType, a.EvaluationColumnId, a.EvaluationColumnRankingOrder, listGroup, null, sr.AreaScores,dateIndex, "季度");
                                    }
                                    //sr.AreaScores = await RankingScore(a.EvaluationColumnId, a.EvaluationColumnRankingOrder, listGroup, sr.AreaScores);
                                    dateIndex++;
                                    data2 = data2.AddMonths(3);
                                }
                                foreach (var aAreaScores in sr.AreaScores)
                                {
                                    if (!string.IsNullOrEmpty(aAreaScores.reason))
                                    {
                                        aAreaScores.reason = a.EvaluationColumnColumn + "(" + aAreaScores.reason + ")";
                                    }
                                }
                            }
                            break;
                        case "3"://第三条
                            var data3 = startDate;
                            var dateIndex2 = 1;
                                while (data3.AddDays(1) < endDate)
                                {
                                    //平均办理时长
                                    var listGroup = list.Where(x => x.PetitionTime >= data3 && x.PetitionTime < data3.AddMonths(3)).GroupBy(x => x.PetitionAreaId).Select(x => new AreaAvg
                                    {
                                        areaId = x.Key.Value,
                                        areaName = x.Select(x => x.PetitionAreaName).FirstOrDefault(),
                                        avg =decimal.Parse(x.Sum(y => y.PetitionAvgDuration).ToString())
                                    }).ToList();
                                if (listGroup.Count != 0)
                                {
                                    var count = listGroup.Count();
                                    var sum = listGroup.Sum(x => (decimal)x.avg);
                                    var allavg = sum / decimal.Parse(count.ToString());//全市均值
                                    listGroup = listGroup.Where(x => x.avg > allavg).ToList();

                                    //获取该季度分数
                                    if (listGroup.Count != 0)
                                    {
                                        sr.AreaScores =await ChoiceDimension(EvaluationRuless, a.EvaluationColumnCalculationType, a.EvaluationColumnId, a.EvaluationColumnRankingOrder, null, listGroup, sr.AreaScores, dateIndex2, "季度");
                                    }
                                }
                                dateIndex2++;
                                data3 = data3.AddMonths(3);
                                //sr.AreaScores = await RankingScore(a.EvaluationColumnId, a.EvaluationColumnRankingOrder, listGroup, sr.AreaScores);
                            }
                            foreach (var aAreaScores in sr.AreaScores)
                            {
                                if (!string.IsNullOrEmpty(aAreaScores.reason))
                                {
                                    aAreaScores.reason = a.EvaluationColumnColumn + "(" + aAreaScores.reason + ")";
                                }
                            }

                            break;
                        case "4":
                            data3 = startDate;
                            dateIndex2 = 1;
                            while (data3.AddDays(1) < endDate)
                            {
                                //办理质量抽查
                                var listGroup = list.Where(x => x.PetitionTime >= data3 && x.PetitionTime < data3.AddMonths(3)).GroupBy(x => x.PetitionAreaId).Select(x => new AreaAvg
                                {
                                    areaId = x.Key.Value,
                                    areaName = x.Select(x => x.PetitionAreaName).FirstOrDefault(),
                                    avg = decimal.Parse(x.Sum(y => y.PetitionQuality).ToString())/x.Count(),
                                    extend=3
                                }).ToList();

                                //获取该季度分数
                                if (listGroup.Count != 0)
                                {
                                    sr.AreaScores =await ChoiceDimension(EvaluationRuless, a.EvaluationColumnCalculationType, a.EvaluationColumnId, a.EvaluationColumnRankingOrder, null, listGroup, sr.AreaScores, dateIndex2, "季度");
                                }
                                data3 = data3.AddMonths(3);
                                dateIndex2++;
                                //sr.AreaScores = await RankingScore(a.EvaluationColumnId, a.EvaluationColumnRankingOrder, listGroup, sr.AreaScores);
                            }
                            foreach (var aAreaScores in sr.AreaScores)
                            {
                                if (!string.IsNullOrEmpty(aAreaScores.reason))
                                {
                                    aAreaScores.reason = a.EvaluationColumnColumn + "(" + aAreaScores.reason + ")";
                                }
                            }
                            break;
                        case "5":

                            data3 = startDate;
                            dateIndex2 = 1;
                            while (data3.AddDays(1) < endDate)
                            {
                                //未按要求进行整改闭环或未按时报送闭环
                                var listGroup = list.Where(x => x.PetitionTime >= data3 && x.PetitionTime < data3.AddMonths(3)).GroupBy(x => x.PetitionAreaId).Select(x => new AreaCount
                                {
                                    areaId = x.Key.Value,
                                    areaName = x.Select(x => x.PetitionAreaName).FirstOrDefault(),
                                    count = x.Sum(x=>x.PetitionClosedLoop)
                                   
                                }).ToList();

                                //获取该季度分数
                                if (listGroup.Count != 0)
                                {
                                    sr.AreaScores =await ChoiceDimension(EvaluationRuless, a.EvaluationColumnCalculationType, a.EvaluationColumnId, a.EvaluationColumnRankingOrder, listGroup, null, sr.AreaScores, dateIndex2, "季度");
                                }
                                dateIndex2++;
                                data3 = data3.AddMonths(3);
                                //sr.AreaScores = await RankingScore(a.EvaluationColumnId, a.EvaluationColumnRankingOrder, listGroup, sr.AreaScores);
                            }
                            foreach (var aAreaScores in sr.AreaScores)
                            {
                                if (!string.IsNullOrEmpty(aAreaScores.reason))
                                {
                                    aAreaScores.reason = a.EvaluationColumnColumn + "(" + aAreaScores.reason + ")";
                                }
                            }
                            break;
                        case "6":
                            data3 = startDate;
                            dateIndex2 = 1;
                            while (data3.AddDays(1) < endDate)
                            {
                                //处置率
                                var listGroup = list.Where(x => x.PetitionTime >= data3 && x.PetitionTime < data3.AddMonths(3)).GroupBy(x => x.PetitionAreaId).Select(x => new AreaAvg
                                {
                                    areaId = x.Key.Value,
                                    areaName = x.Select(x => x.PetitionAreaName).FirstOrDefault(),
                                    avg =decimal.Parse(x.Sum(x => x.PetitionDisposalRate).ToString()),
                                    extend=3

                                }).ToList();

                                //获取该季度分数
                                if (listGroup.Count != 0)
                                {
                                    sr.AreaScores =await ChoiceDimension(EvaluationRuless, a.EvaluationColumnCalculationType, a.EvaluationColumnId, a.EvaluationColumnRankingOrder, null, listGroup, sr.AreaScores, dateIndex2, "季度");
                                }
                                data3 = data3.AddMonths(3);
                                dateIndex2++;
                                //sr.AreaScores = await RankingScore(a.EvaluationColumnId, a.EvaluationColumnRankingOrder, listGroup, sr.AreaScores);
                            }
                            foreach (var aAreaScores in sr.AreaScores)
                            {
                                if (!string.IsNullOrEmpty(aAreaScores.reason))
                                {
                                    aAreaScores.reason = a.EvaluationColumnColumn + "(" + aAreaScores.reason + ")";
                                }
                            }
                            break;
                    }
                    srList.Add(sr);
                }
                return srList;
            }

        }
        /// <summary>
        /// 信访满意率
        /// </summary>
        /// <param name="ColSonList"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="EvaluationRuless"></param>
        /// <returns></returns>
        private async Task<object> GetPetitionSatisfaction(List<EvaluationColumn> ColSonList, DateTime startDate, DateTime endDate, List<EvaluationRules> EvaluationRuless)
        {
            using (var db = new NingBoServeContext())
            {
                List<ScoreReturn> srList = new List<ScoreReturn>();
                foreach (var a in ColSonList)
                {
                    var rules = await db.EvaluationRuless.Where(x => x.EvaluationRulesColumnId == a.EvaluationColumnId).ToListAsync();

                    //如果结束日期是当年，需要排除当前时间所在季度数据                      
                    var firstDate = DateTime.Parse(DateTime.Now.AddMonths(0 - ((DateTime.Now.Month - 1) % 3)).AddDays(1 - DateTime.Now.Day).ToString("yyyy-MM-dd"));//本季度第一天； 
                    if (endDate > firstDate)
                    {
                        endDate = firstDate;
                    }
                    //获取符合时间范围的数据
                    var list = await db.Petitions.Where(x => x.PetitionTime >= startDate && x.PetitionTime < endDate).ToListAsync();

                    //获取所有的区县名称
                    var areaNameList = db.AreaInfos.Select(x => new AreaScore
                    {
                        areaId = x.AreaInfoId,
                        areaName = x.AreaInfoName,
                        //score = a.EvaluationColumnScore,
                        maxScore= a.EvaluationColumnScore
                    }).ToList();
                    //返回内容
                    ScoreReturn sr = new ScoreReturn();
                    sr.code = a.EvaluationColumnCode;//标识
                    sr.index = a.EvaluationColumnIndex;//序号
                    sr.AreaScores = areaNameList;
                    switch (a.EvaluationColumnIndex)
                    {

                        case "1":
                            var data = startDate;
                            var dateIndex = 1;
                            while (data.AddDays(1) < endDate)
                            {
                                //满意率
                                var listGroup = list.Where(x => x.PetitionTime >= data && x.PetitionTime < data.AddMonths(3)).GroupBy(x => x.PetitionAreaId).Select(x => new AreaAvg
                                {
                                    areaId = x.Key.Value,
                                    areaName = x.Select(x => x.PetitionAreaName).FirstOrDefault(),
                                    avg = decimal.Parse(x.Sum(x => x.PetitionSatisfactionRate).ToString())/x.Count(),
                                    extend = 3

                                }).ToList();
                                //评分不能使用通用，此处写死
                                if (listGroup.Count != 0)
                                {

                                    //获取满分分数
                                    var fullMark = await dbContext.EvaluationColumns.Where(x => x.EvaluationColumnId == a.EvaluationColumnId).Select(x => x.EvaluationColumnScore).FirstOrDefaultAsync();
                                    //扣分原因处显示的扣分量
                                    foreach (var alg in listGroup)
                                    {
                                        decimal reasonScore = 0M;
                                        var asccores = sr.AreaScores.Where(x => x.areaId == alg.areaId).FirstOrDefault();
                                        asccores.fullMark = fullMark;
                                        if (alg.avg < 80)
                                        {                                           
                                            //asccores.score = asccores.score - 2;
                                            asccores.deductMarks = asccores.deductMarks??0+2;
                                            asccores.score = asccores.fullMark - asccores.deductMarks;
                                            reasonScore = 2;
                                          
                                        }
                                        else if (alg.avg >= 80 && alg.avg < 85)
                                        {
                                           
                                            //asccores.score = asccores.score - 1;
                                            asccores.deductMarks = asccores.deductMarks ?? 0 + 1;
                                            asccores.score = asccores.fullMark - asccores.deductMarks;
                                            reasonScore = 1;

                                        }
                                        else
                                        {                                           
                                            //asccores.score = asccores.score - (1 - alg.avg / 100) * 2;
                                            asccores.deductMarks = asccores.deductMarks ?? 0 + ((1 - alg.avg / 100) * 2);
                                            asccores.score = asccores.fullMark - asccores.deductMarks;
                                            reasonScore = ((1 - alg.avg / 100) * 2)??0;
                                        }

                                        if (asccores.score < 0)
                                        {
                                            asccores.deductMarks = asccores.maxScore;
                                            reasonScore = reasonScore + asccores.score ?? 0;
                                            asccores.score = 0;
                                        }
                                        if (reasonScore != 0)
                                        {
                                            //扣分原因
                                            var reason = GetDeductMarksReason(reasonScore, alg.avg.ToString(), 1, dateIndex, "季度");
                                            if (string.IsNullOrEmpty(asccores.reason))
                                            {
                                                asccores.reason = reason;
                                            }
                                            else
                                            {
                                                asccores.reason += ";" + reason;
                                            }
                                        }
                                    }
                                    foreach (var aanl in areaNameList)
                                    {
                                        //当没有扣分时，分数等于空或零直接赋予满分
                                        if ((!aanl.deductMarks.HasValue || aanl.deductMarks == 0) && (!aanl.score.HasValue || aanl.score == 0))
                                        {
                                            aanl.score = fullMark;
                                            aanl.fullMark = fullMark;
                                        }
                                    }
                                }
                             
                                data = data.AddMonths(3);
                                
                            }
                            foreach (var aAreaScores in sr.AreaScores)
                            {
                                if (!string.IsNullOrEmpty(aAreaScores.reason))
                                {
                                    aAreaScores.reason = a.EvaluationColumnColumn + "(" + aAreaScores.reason + ")";
                                }
                            }
                            
                            break;
                    }
                    srList.Add(sr);
                }
                return srList;
            }

        }

        /// <summary>
        ///隐患排查发现率
        /// </summary>
        /// <param name="ColSonList"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="EvaluationRuless"></param>
        /// <returns></returns>
        private async Task<object> GetHiddenDanger(List<EvaluationColumn> ColSonList, DateTime startDate, DateTime endDate, List<EvaluationRules> EvaluationRuless)
        {
            using (var db = new NingBoServeContext())
            {
                List<ScoreReturn> srList = new List<ScoreReturn>();
                //去除序号带-的数据
                foreach (var a in ColSonList.Where(x => !x.EvaluationColumnIndex.Contains("-")).ToList())
                {
                    var rules = await db.EvaluationRuless.Where(x => x.EvaluationRulesColumnId == a.EvaluationColumnId).ToListAsync();

                    //获取所有的区县名称
                    var areaNameList = db.AreaInfos.Select(x => new AreaScore
                    {
                        areaId = x.AreaInfoId,
                        areaName = x.AreaInfoName,
                        //score = a.EvaluationColumnScore
                    }).ToList();
                    //返回内容
                    ScoreReturn sr = new ScoreReturn();
                    sr.code = a.EvaluationColumnCode;//标识
                    sr.index = a.EvaluationColumnIndex;//序号
                    sr.AreaScores = areaNameList;
                    switch (a.EvaluationColumnIndex)
                    {
                        case "1":
                            //暂无数据
                            break;

                    }
                    srList.Add(sr);
                }
                return srList;
            }
        }
        /// <summary>
        ///整改闭环数
        /// </summary>
        /// <param name="ColSonList"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="EvaluationRuless"></param>
        /// <returns></returns>
        private async Task<object> GetAbarbeitung(List<EvaluationColumn> ColSonList, DateTime startDate, DateTime endDate, List<EvaluationRules> EvaluationRuless)
        {
            using (var db = new NingBoServeContext())
            {
                List<ScoreReturn> srList = new List<ScoreReturn>();
                //去除序号带-的数据
                foreach (var a in ColSonList.Where(x => !x.EvaluationColumnIndex.Contains("-")).ToList())
                {
                    var rules = await db.EvaluationRuless.Where(x => x.EvaluationRulesColumnId == a.EvaluationColumnId).ToListAsync();

                    //获取所有的区县名称
                    var areaNameList = db.AreaInfos.Select(x => new AreaScore
                    {
                        areaId = x.AreaInfoId,
                        areaName = x.AreaInfoName,
                        //score = a.EvaluationColumnScore
                    }).ToList();
                    //返回内容
                    ScoreReturn sr = new ScoreReturn();
                    sr.code = a.EvaluationColumnCode;//标识
                    sr.index = a.EvaluationColumnIndex;//序号
                    sr.AreaScores = areaNameList;
                    switch (a.EvaluationColumnIndex)
                    {
                        case "1":
                            //暂无数据
                            break;

                    }
                    srList.Add(sr);
                }
                return srList;
            }
        }

        /// <summary>
        /// 正面清单及培育企业服务值
        /// </summary>
        /// <param name="ColSonList"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="EvaluationRuless"></param>
        /// <returns></returns>
        private async Task<List<ScoreReturn>> GetPositiveList(List<EvaluationColumn> ColSonList, DateTime startDate, DateTime endDate, List<EvaluationRules> EvaluationRuless)
        {
            using (var db = new NingBoServeContext())
            {
                var oldEndDate = endDate;
                List<ScoreReturn> srList = new List<ScoreReturn>();
                foreach (var a in ColSonList)
                {
                    var rules = await db.EvaluationRuless.Where(x => x.EvaluationRulesColumnId == a.EvaluationColumnId).ToListAsync();
                    var year = startDate.Year;
                    var list = await db.PositiveLists.Where(x =>x.PositiveListYear==year).Select(x => new
                    {
                        x.PositiveListAreaId,
                        x.PositiveListAreaName,
                        x.PositiveListTeam,//是否组建队伍
                        x.PositiveListServiceEnterprise,//服务企业数
                        x.PositiveListNurtureEnterprise,//培育企业数
                        x.PositiveListProblemFound,//问题数
                    }).ToListAsync();
                    //获取所有的区县名称
                    var areaNameList = db.AreaInfos.Select(x => new AreaScore
                    {
                        areaId = x.AreaInfoId,
                        areaName = x.AreaInfoName,
                        //score = a.EvaluationColumnScore,
                        maxScore=a.EvaluationColumnScore
                    }).ToList();
                    //返回内容
                    ScoreReturn sr = new ScoreReturn();
                    sr.code = a.EvaluationColumnCode;//标识
                    sr.index = a.EvaluationColumnIndex;//序号
                    sr.AreaScores = areaNameList;
                    switch (a.EvaluationColumnIndex)
                    {
                        
                        case "1":                                              
                            var data = startDate;
                            var listGroup = list.GroupBy(x => x.PositiveListAreaId).Select(x => new AreaCount()
                            {
                                areaId = x.Key.Value,
                                areaName = x.Select(y => y.PositiveListAreaName).FirstOrDefault(),
                                count = x.Sum(y => y.PositiveListTeam) == 0 ? 1 : 0
                            }).ToList();

                            //获取分数
                            if (listGroup.Count != 0)
                            {
                                sr.AreaScores =await ChoiceDimension(EvaluationRuless, a.EvaluationColumnCalculationType, a.EvaluationColumnId, a.EvaluationColumnRankingOrder, listGroup, null, sr.AreaScores, null, "当年");
                                foreach (var aAreaScores in sr.AreaScores)
                                {
                                    if (!string.IsNullOrEmpty(aAreaScores.reason))
                                    {
                                        aAreaScores.reason = a.EvaluationColumnColumn + "(" + aAreaScores.reason + ")";
                                    }
                                }
                            }
                            
                            break;
                        case "2":                                                      
                            data = startDate;
                            var avglistGroup = list.GroupBy(x => x.PositiveListAreaId).Select(x => new AreaAvg()
                            {
                                areaId = x.Key.Value,
                                areaName = x.Select(y => y.PositiveListAreaName).FirstOrDefault(),
                                avg = decimal.Parse(x.Sum(x=>x.PositiveListServiceEnterprise).ToString())/decimal.Parse(x.Sum(x=>x.PositiveListNurtureEnterprise).ToString())
                            }).ToList();

                            //评分不能使用通用，此处写死
                            if (avglistGroup.Count != 0)
                            {
                                //获取满分分数
                                var fullMark = await dbContext.EvaluationColumns.Where(x => x.EvaluationColumnId == a.EvaluationColumnId).Select(x => x.EvaluationColumnScore).FirstOrDefaultAsync();
                                foreach (var alg in avglistGroup)
                                {
                                    decimal reasonScore = 0M;
                                    var asccores = sr.AreaScores.Where(x => x.areaId == alg.areaId).FirstOrDefault();
                                    asccores.fullMark = fullMark;
                                    if (asccores != null)
                                    {
                                        //asccores.score =  (alg.avg * 2);
                                        asccores.deductMarks = asccores.maxScore - (alg.avg * 2);
                                        reasonScore =2- (alg.avg * 2)??0;
                                        asccores.score = asccores.fullMark - asccores.deductMarks;
                                        if (asccores.score > 2)
                                        {
                                            asccores.deductMarks = 0;
                                            reasonScore = 0;
                                            asccores.score = 2;
                                        }
                                    }
                                    if (reasonScore != 0)
                                    {
                                        //扣分原因
                                        var reason = GetDeductMarksReason(reasonScore, alg.avg.ToString(), 1, null, "当年");
                                        if (string.IsNullOrEmpty(asccores.reason))
                                        {
                                            asccores.reason = reason;
                                        }
                                        else
                                        {
                                            asccores.reason += ";" + reason;
                                        }
                                    }

                                    foreach (var aanl in areaNameList)
                                    {
                                        //当没有扣分时，分数等于空或零直接赋予满分
                                        if ((!aanl.deductMarks.HasValue || aanl.deductMarks == 0) && (!aanl.score.HasValue || aanl.score == 0))
                                        {
                                            aanl.score = fullMark;
                                            aanl.fullMark = fullMark;
                                        }
                                    }
                                }
                                foreach (var aAreaScores in sr.AreaScores)
                                {
                                    if (!string.IsNullOrEmpty(aAreaScores.reason))
                                    {
                                        aAreaScores.reason = a.EvaluationColumnColumn + "(" + aAreaScores.reason + ")";
                                    }
                                }
                            }
                            break;
                        case "3":
                            data = startDate;
                            avglistGroup = list.GroupBy(x => x.PositiveListAreaId).Select(x => new AreaAvg()
                            {
                                areaId = x.Key.Value,
                                areaName = x.Select(y => y.PositiveListAreaName).FirstOrDefault(),
                                avg = decimal.Parse(x.Sum(x => x.PositiveListProblemFound).ToString()) / decimal.Parse(x.Sum(x => x.PositiveListServiceEnterprise).ToString())
                            }).OrderByDescending(x=>x.avg).ToList();
                            var i = 1;
                            //评分不能使用通用，此处写死
                            //问题率 = 服务治理抽查发现问题数/当年服务企业数，按问题率倒序排名，后3名分别扣0.5分，1分，2分，后3名发现问题率在第1名的2倍以内的减半扣分。
                            if (avglistGroup.Count != 0)
                            {
                                //获取满分分数
                                var fullMark = await dbContext.EvaluationColumns.Where(x => x.EvaluationColumnId == a.EvaluationColumnId).Select(x => x.EvaluationColumnScore).FirstOrDefaultAsync();
                                foreach (var alg in avglistGroup)
                                {
                                    var str = ""; //扣分条件
                                    var asccores = sr.AreaScores.Where(x => x.areaId == alg.areaId).FirstOrDefault();
                                    asccores.fullMark = fullMark;
                                    if (asccores != null)
                                    {
                                        if (alg.avg <= avglistGroup[avglistGroup.Count - 1].avg * 2)
                                        {
                                            switch (i)
                                            {
                                                case 1:
                                                    //asccores.score = asccores.score - 1;
                                                    asccores.deductMarks = 1;
                                                    asccores.score = asccores.fullMark - asccores.deductMarks;
                                                    str = "倒数第1名，但是在第1名两倍以内";
                                                    break;
                                                case 2:
                                                    asccores.score = asccores.score - 0.5M;
                                                    asccores.deductMarks = 0.5M;
                                                    asccores.score = asccores.fullMark - asccores.deductMarks;
                                                    str = "倒数第2名，但是在第1名两倍以内";
                                                    break;
                                                case 3:
                                                    asccores.score = asccores.score - 0.25M;
                                                    asccores.deductMarks = 0.25M;
                                                    asccores.score = asccores.fullMark - asccores.deductMarks;
                                                    str = "倒数第3名，但是在第1名两倍以内";
                                                    break;
                                                default:
                                                    break;
                                            }
                                            
                                        }
                                        else
                                        {
                                            switch (i)
                                            {
                                                case 1:
                                                    asccores.score = asccores.score - 2;
                                                    asccores.deductMarks = 2;
                                                    asccores.score = asccores.fullMark - asccores.deductMarks;
                                                    str = "倒数第1名";
                                                    break;
                                                case 2:
                                                    asccores.score = asccores.score - 1;
                                                    asccores.deductMarks = 1;
                                                    asccores.score = asccores.fullMark - asccores.deductMarks;
                                                    str = "倒数第2名";
                                                    break;
                                                case 3:
                                                    asccores.score = asccores.score - 0.5M;
                                                    asccores.deductMarks = 0.5M;
                                                    asccores.score = asccores.fullMark - asccores.deductMarks;
                                                    str = "倒数第3名";
                                                    break;
                                                default:
                                                    break;
                                            }
                                        }

                                    }
                                    if (asccores.deductMarks!=null&&asccores.deductMarks != 0)
                                    {
                                        //扣分原因
                                        var reason = GetDeductMarksReason(asccores.deductMarks, str, 1, null, "当年");
                                        if (string.IsNullOrEmpty(asccores.reason))
                                        {
                                            asccores.reason = reason;
                                        }
                                        else
                                        {
                                            asccores.reason += ";" + reason;
                                        }
                                    }
                                    foreach (var aanl in areaNameList)
                                    {
                                        //当没有扣分时，分数等于空或零直接赋予满分
                                        if ((!aanl.deductMarks.HasValue || aanl.deductMarks == 0) && (!aanl.score.HasValue || aanl.score == 0))
                                        {
                                            aanl.score = fullMark;
                                            aanl.fullMark = fullMark;
                                        }
                                    }
                                    i++;
                                }
                                foreach (var aAreaScores in sr.AreaScores)
                                {
                                    if (!string.IsNullOrEmpty(aAreaScores.reason))
                                    {
                                        aAreaScores.reason = a.EvaluationColumnColumn + "(" + aAreaScores.reason + ")";
                                    }
                                }
                            }
                            break;

                    }
                    srList.Add(sr);
                }
                return srList;
            }

        }
        /// <summary>
        ///满意度
        /// </summary>
        /// <param name="ColSonList"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="EvaluationRuless"></param>
        /// <returns></returns>
        private async Task<object> GetSatisfaction(List<EvaluationColumn> ColSonList, DateTime startDate, DateTime endDate, List<EvaluationRules> EvaluationRuless)
        {
            using (var db = new NingBoServeContext())
            {
                List<ScoreReturn> srList = new List<ScoreReturn>();
                foreach (var a in ColSonList)
                {
                    var rules = await db.EvaluationRuless.Where(x => x.EvaluationRulesColumnId == a.EvaluationColumnId).ToListAsync();
                    var list = await db.Satisfactions.Where(x => x.SatisfactionDate >= startDate && x.SatisfactionDate < endDate ).ToListAsync();
                    //获取所有的区县名称
                    var areaNameList = db.AreaInfos.Select(x => new AreaScore
                    {
                        areaId = x.AreaInfoId,
                        areaName = x.AreaInfoName,
                        score = 0,
                        maxScore = a.EvaluationColumnScore
                    }).ToList();
                    //返回内容
                    ScoreReturn sr = new ScoreReturn();
                    sr.code = a.EvaluationColumnCode;//标识
                    sr.index = a.EvaluationColumnIndex;//序号
                    sr.AreaScores = areaNameList;
                    switch (a.EvaluationColumnIndex)
                    {
                        case "1"://第一条                                                      
                            var listGroup = list.GroupBy(x => x.SatisfactionAreaId).Select(x => new AreaAvg
                            {
                                areaId = x.Key.Value,
                                areaName = x.Select(y => y.SatisfactionAreaName).FirstOrDefault(),
                                avg = decimal.Parse(x.Sum(y => y.SatisfactionScore).ToString()),
                                reason=x.Select(y=>y.SatisfactionReason).FirstOrDefault()
                            }).ToList();
                            //获取分数
                            if (listGroup.Count != 0)
                            {
                                sr.AreaScores =await ChoiceDimension(EvaluationRuless, a.EvaluationColumnCalculationType, a.EvaluationColumnId, a.EvaluationColumnRankingOrder, null, listGroup, sr.AreaScores,null, "当年");
                            }
                            foreach (var aAreaScores in sr.AreaScores)
                            {
                                if (!string.IsNullOrEmpty(aAreaScores.reason))
                                {
                                    aAreaScores.reason = a.EvaluationColumnColumn + "(" + aAreaScores.reason + ")";
                                }
                            }
                            break;
                    }
                    srList.Add(sr);
                }
                return srList;
            }
        }

        /// <summary>
        ///加减分
        /// </summary>
        /// <param name="ColSonList"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="EvaluationRuless"></param>
        /// <returns></returns>
        private async Task<object> GetPlusminusGrade(List<EvaluationColumn> ColSonList, DateTime startDate, DateTime endDate, List<EvaluationRules> EvaluationRuless)
        {
            using (var db = new NingBoServeContext())
            {
                List<ScoreReturn> srList = new List<ScoreReturn>();
                var a = ColSonList[0];
                    var rules = await db.EvaluationRuless.Where(x => x.EvaluationRulesColumnId == a.EvaluationColumnId).ToListAsync();
                    var list = await db.PlusminusGrades.Where(x => x.PlusminusGradeEndTime >= startDate && x.PlusminusGradeEndTime < endDate).ToListAsync();
                    //获取所有的区县名称
                    var areaNameList = db.AreaInfos.Select(x => new AreaScore
                    {
                        areaId = x.AreaInfoId,
                        areaName = x.AreaInfoName,
                        score = 0                       
                    }).ToList();
                    //返回内容
                    ScoreReturn sr = new ScoreReturn();
                    sr.code = a.EvaluationColumnCode;//标识
                    sr.index = a.EvaluationColumnIndex;//序号
                    sr.AreaScores = areaNameList;
                    switch (a.EvaluationColumnIndex)
                    {
                        case "1"://第一条
                                 //直接获取得分
                        var listGroup = list.GroupBy(x => x.PlusminusGradeAreaId).Select(x => new AreaAvg
                        {
                            areaId = x.Key,
                            areaName = x.Select(y => y.PlusminusGradeAreaName).FirstOrDefault(),
                            avg = x.Select(y => y.PlusminusGradeIsAdd).FirstOrDefault() == 1 ? (decimal.Parse(x.Sum(y => y.PlusminusGradeScore).ToString())) : (-1 * decimal.Parse(x.Sum(y => y.PlusminusGradeScore).ToString())),
                            reasonList = x.Select(y => y.PlusminusGradeCause).ToList()
                        }).ToList();
                        //获取分数
                        if (listGroup.Count != 0)
                        {
                            foreach (var alg in listGroup)
                            {
                                var asccores = sr.AreaScores.Where(x => x.areaId == alg.areaId).FirstOrDefault();
                                //此处加分显示为负数，因为字段名为扣分，负分即为加分
                                asccores.score = asccores.score + alg.avg;
                                asccores.deductMarks = -alg.avg;
                                if (asccores.score > 15) {
                                    asccores.score = 15;
                                    asccores.deductMarks = -15;
                                }
                                //if (asccores.score < -15) {
                                //    asccores.score = 15;
                                //    asccores.deductMarks = 15;
                                //}
                                //获取加减分原因
                                foreach(var arl in alg.reasonList)
                                if (string.IsNullOrEmpty(asccores.reason))
                                {
                                    asccores.reason = arl;
                                }
                                else {
                                    asccores.reason = asccores.reason+";" + arl;
                                }
                                
                            }
                        }
                            break;
                    }
                    srList.Add(sr);
                return srList;
            }
                
            
        }
        


        /// <summary>
        ///  通过计算维度选择方法
        /// </summary>
        /// <param name="Type">计算类型（0排名计分，1数量计分,2限值计分,3历史数据对比）</param>
        /// <param name="columnId"></param>
        /// <param name="rankingOrder">排名顺序（0正序，1倒序）</param>
        /// <param name="listGroup">计数型数据List</param>
        /// <param name="avgListGroup">平均或率型数据List</param>
        /// <param name="areaNameList"></param>
        ///  <param name="EvaluationRuless"></param>
        /// <returns></returns>
        private async Task<List<AreaScore>> ChoiceDimension(List<EvaluationRules> EvaluationRuless, int? Type,Guid columnId, int? rankingOrder, List<AreaCount> listGroup, List<AreaAvg> avgListGroup, List<AreaScore> areaNameList,int? dateIndex=null,string dateName=null,string column=null ) {
            switch (Type) {
                case 0://排序
                    if (listGroup != null)//计数类型数据排名
                    {
                        return  await RankingScore(EvaluationRuless,columnId, rankingOrder, listGroup, areaNameList, dateIndex, dateName, column);
                    }
                    else
                    { //计算评价或者啥啥率 数据排名
                        return  await RankingScore(EvaluationRuless, columnId, rankingOrder, avgListGroup, areaNameList, dateIndex, dateName, column);
                    }
                case 1://数量计分
                    if (listGroup != null)//计数类型数据排名
                    {
                        return await NumberScoring(EvaluationRuless, columnId, rankingOrder, listGroup, areaNameList, dateIndex, dateName, column);
                    }
                    else {
                        return await NumberScoring(EvaluationRuless, columnId, rankingOrder, avgListGroup, areaNameList);
                    }
            
                case 2://限值计分
                    return  await LimitScoring(EvaluationRuless,columnId, rankingOrder, avgListGroup, areaNameList, dateIndex, dateName, column);
                default:                   
                    return new List<AreaScore>();
                     
            }
        }

        /// <summary>
        /// 排名计分通用计算（统计数量排名）
        /// </summary>
        private async Task<List<AreaScore>> RankingScore(List<EvaluationRules> EvaluationRuless, Guid columnId,int? rankingOrder,List<AreaCount> listGroup, List<AreaScore> areaNameList, int? dateIndex = null, string dateName = null,string column=null) {
            //0正序 1倒序
            if (rankingOrder == 0)
            {
                listGroup = listGroup.OrderBy(x => x.count).ToList();
            }
            else
            {
                listGroup = listGroup.OrderByDescending(x => x.count).ToList();
            }
            //获取满分分数
            var fullMark = await dbContext.EvaluationColumns.Where(x => x.EvaluationColumnId == columnId).Select(x => x.EvaluationColumnScore).FirstOrDefaultAsync();
            //获取子表信息
            var rules = EvaluationRuless.Where(x => x.EvaluationRulesColumnId == columnId).ToList();
             //修改区县当前总分
             var i = 1;
            foreach (var alg in listGroup)
            {
                var model = areaNameList.Where(x => x.areaId == alg.areaId).FirstOrDefault();

                //当数量为0时，说明没数据，不加分也不扣分
                if (alg.count != 0)
                {
                    //获取是加分还是减分，分值
                    var rulesInfo = rules.Where(x => x.EvaluationRulesRanking == i).FirstOrDefault();
                    model.fullMark = fullMark;
                    //判断是加分还是减分,0加分 1减分
                    if (rulesInfo != null)
                    {
                        //扣分原因扣分量
                        var reasonScore = 0M;
                        if (rulesInfo.EvaluationRulesScoringType == 0)
                        {
                            model.score = model.score + rulesInfo.EvaluationRulesScore;
                        }
                        else
                        {
                            //model.score = model.score - rulesInfo.EvaluationRulesScore;
                            reasonScore = rulesInfo.EvaluationRulesScore.Value;
                            if (model.deductMarks.HasValue)
                            {
                                model.deductMarks += rulesInfo.EvaluationRulesScore;
                            }
                            else
                            {
                                model.deductMarks = rulesInfo.EvaluationRulesScore;
                            }
                            //分数等于满分减去扣分
                            model.score = model.fullMark - model.deductMarks;
                            if (model.score < 0)
                            {

                                //分数不能被扣为负数，当扣分超出限制获取将分数扣为0分的扣分数
                                model.deductMarks = model.maxScore ?? 0;
                                //获取真实扣分量
                                reasonScore = reasonScore + model.score.Value;
                                //分数不能被扣为负数，将分数设置为0分
                                model.score = 0;
                            }
                        }
                        if (rulesInfo.EvaluationRulesScore.HasValue && rulesInfo.EvaluationRulesScore != 0)
                        {
                            //生成扣分原因
                            var str = "";
                            if (i > 3)
                            {
                                str = "未达到标准";
                            }
                            else
                            {
                                str = "第" + i + "名";
                                if (rankingOrder == 1)
                                {
                                    str = "倒数第" + i + "名";
                                }

                            }
                            var reason = GetDeductMarksReason(reasonScore, str, rulesInfo.EvaluationRulesScoringType, dateIndex, dateName);
                            //如果传了扣分标准过来，就直接加上
                            if (!string.IsNullOrEmpty(column))
                            {
                                reason = column + "(" + reason + ")";
                            }

                            if (string.IsNullOrEmpty(model.reason))
                            {
                                model.reason = reason;
                            }
                            else
                            {
                                model.reason += ";" + reason;
                            }
                        }
                    }
                    else
                    {
                        //当没有扣分时，显示满分
                        if (model.score == 0)
                        {
                            model.score = model.fullMark;
                        }
                    }


                }
                
                i++;
            }

            foreach (var a in areaNameList) {
                //当没有扣分时，分数等于空或零直接赋予满分
                if ((!a.deductMarks.HasValue || a.deductMarks == 0) && (!a.score.HasValue || a.score == 0))
                {
                    a.score = fullMark;
                    a.fullMark = fullMark;
                }
            }
            return areaNameList;
        }

        /// <summary>
        /// 排名计分通用计算（统计平均值）
        /// </summary>
        private async Task<List<AreaScore>> RankingScore(List<EvaluationRules> EvaluationRuless, Guid columnId, int? rankingOrder, List<AreaAvg> listGroup, List<AreaScore> areaNameList, int? dateIndex = null, string dateName = null,string column=null)
        {
            //0正序 1倒序
            if (rankingOrder == 0)
            {
                listGroup = listGroup.OrderBy(x => x.avg).ToList();
            }
            else
            {
                listGroup = listGroup.OrderByDescending(x => x.avg).ToList();
            }
            //获取满分分数
          
            var columnInfo = await dbContext.EvaluationColumns.Where(x => x.EvaluationColumnId == columnId).FirstOrDefaultAsync();
            var fullMark = columnInfo.EvaluationColumnScore;
            if (fullMark == null)
            {
                fullMark = await dbContext.EvaluationColumns.Where(x => x.EvaluationColumnId == columnInfo.EvaluationColumnParentId).Select(x => x.EvaluationColumnScore).FirstOrDefaultAsync();
            }
            //获取子表信息       
            var rules = EvaluationRuless.Where(x => x.EvaluationRulesColumnId == columnId).Select(x => new { x.EvaluationRulesScoringType, x.EvaluationRulesScore, x.EvaluationRulesRanking }).ToList();
            //修改区县当前总分
            var i = 1;
            foreach (var alg in listGroup)
            {
                ////当数量为0时，说明没数据，不加分也不扣分
                //if (alg.avg != 0)
                //{
                var model = areaNameList.Where(x => x.areaId == alg.areaId).FirstOrDefault();

                model.fullMark = fullMark;
                    var ranking = i;
                    if (ranking > 3) ranking = -1;
                    //获取是加分还是减分，分值
                    var rulesInfo = rules.Where(x => x.EvaluationRulesRanking == ranking).Select(x => new { x.EvaluationRulesScoringType, x.EvaluationRulesScore }).FirstOrDefault();
                if (rulesInfo != null)
                {
                    var Score = rulesInfo.EvaluationRulesScore;
                    //为2时，说明可以免扣分
                    if (alg.extend == 2)
                    {
                        Score = 0;
                    }
                    //扣分原因扣分量
                    var reasonScore = 0M;
                    //判断是加分还是减分,0加分 1减分
                    if (rulesInfo.EvaluationRulesScoringType == 0)
                    {
                        model.score = model.score + Score;
                    }
                    else
                    {
                        //model.score = model.score - Score;
                        reasonScore = Score.Value;
                        if (model.deductMarks.HasValue)
                        {
                            model.deductMarks += Score;
                        }
                        else
                        {
                            model.deductMarks = Score;
                        }
                        //分数等于满分减去扣分
                        model.score = model.fullMark - model.deductMarks;

                        if (model.score < 0)
                        {
                            //分数不能被扣为负数，当扣分超出限制获取将分数扣为0分的扣分数
                            model.deductMarks = model.maxScore ?? 0;
                            //获取真实扣分量
                            reasonScore = reasonScore + model.score.Value;
                            //分数不能被扣为负数，将分数设置为0分
                            model.score = 0;
                        }
                    }

                    if (Score.HasValue && Score != 0)
                    {
                        //生成扣分原因
                        var str = "";
                        if (i > 3)
                        {
                            str = "未达到标准";
                        }
                        else
                        {
                            str = "第" + i + "名";
                            if (rankingOrder == 1)
                            {
                                str = "倒数第" + i + "名";
                            }
                        }

                        var reason = GetDeductMarksReason(reasonScore, str, rulesInfo.EvaluationRulesScoringType, dateIndex, dateName);
                        //如果传了扣分标准过来，就直接加上
                        if (!string.IsNullOrEmpty(column))
                        {
                            reason = column + "(" + reason + ")";
                        }

                        if (string.IsNullOrEmpty(model.reason))
                        {
                            model.reason = reason;
                        }
                        else
                        {
                            model.reason += ";" + reason;
                        }
                    }
                }
                else
                {
                    //当没有扣分时，显示满分
                    if (model.score == 0)
                    {
                        model.score = model.fullMark;
                    }

                }
                //}
                i++;
            }
            foreach (var a in areaNameList)
            {
                //当没有扣分时，分数等于空或零直接赋予满分
                if ((!a.deductMarks.HasValue || a.deductMarks == 0) && (!a.score.HasValue || a.score == 0))
                {
                    a.score = fullMark;
                    a.fullMark = fullMark;
                }
            }          
            return areaNameList;
        }
        /// <summary>
        /// 数量计分通用模块
        /// </summary>
        /// <param name="columnId"></param>
        /// <param name="rankingOrder"></param>
        /// <param name="listGroup"></param>
        /// <param name="areaNameList"></param>
        /// <returns></returns>
        private async Task<List<AreaScore>> NumberScoring(List<EvaluationRules> EvaluationRuless, Guid columnId, int? rankingOrder, List<AreaCount> listGroup, List<AreaScore> areaNameList, int? dateIndex = null, string dateName = null, string column = null)
        {
            //获取子表数据
            var rules = EvaluationRuless.Where(x => x.EvaluationRulesColumnId == columnId).Select(x => new { x.EvaluationRulesScoringType, x.EvaluationRulesScore }).FirstOrDefault();
            //获取满分分数
           
            var columnInfo = await dbContext.EvaluationColumns.Where(x => x.EvaluationColumnId == columnId).FirstOrDefaultAsync();
            var fullMark = columnInfo.EvaluationColumnScore;
            if (fullMark == null)
            {
                fullMark = await dbContext.EvaluationColumns.Where(x => x.EvaluationColumnId == columnInfo.EvaluationColumnParentId).Select(x => x.EvaluationColumnScore).FirstOrDefaultAsync();
            }
           
            foreach (var alg in listGroup)
            {
                //当数量为0时，说明没数据，不加分也不扣分

                    var model = areaNameList.Where(x => x.areaId == alg.areaId).FirstOrDefault();
                model.fullMark = fullMark;
                if (rules != null && model != null)
                    {
                        decimal? reasonScore = 0M;
                        //判断是加分还是减分,0加分 1减分
                        if (rules.EvaluationRulesScoringType == 0)
                        {
                            model.score = model.score + (alg.count * rules.EvaluationRulesScore);
                        }
                        else
                        {
                            //model.score = model.score - (alg.count * rules.EvaluationRulesScore);
                            model.deductMarks = (model.deductMarks ?? 0) + (alg.count * rules.EvaluationRulesScore);
                            reasonScore = alg.count * rules.EvaluationRulesScore;
                            //分数等于满分减去扣分
                            model.score = model.fullMark - model.deductMarks;
                            if (model.score < 0)
                            {
                                model.deductMarks = model.maxScore;
                                //获取真实扣分量
                                reasonScore = reasonScore + model.score;
                                model.score = 0;
                            }
                        }

                        //生成扣分原因
                        if (alg.count * (rules.EvaluationRulesScore ?? 0) != 0)
                        {
                            var reason = GetDeductMarksReason(reasonScore, alg.count + "次", rules.EvaluationRulesScoringType, dateIndex, dateName);
                            //如果传了扣分标准过来，就直接加上
                            if (!string.IsNullOrEmpty(column))
                            {
                                reason = column + "(" + reason + ")";
                            }

                            if (string.IsNullOrEmpty(model.reason))
                            {
                                model.reason = reason;
                            }
                            else
                            {
                                model.reason += ";" + reason;
                            }
                        }
                    
                }
                
            }
            foreach (var a in areaNameList)
            {
                //当没有扣分时，分数等于空或零直接赋予满分
                if ((!a.deductMarks.HasValue || a.deductMarks == 0) && (!a.score.HasValue || a.score == 0))
                {
                    a.score = fullMark;
                    a.fullMark = fullMark;
                }
            }
            return areaNameList;

        }
        /// <summary>
        /// 数量计分通用模块
        /// </summary>
        /// <param name="columnId"></param>
        /// <param name="rankingOrder"></param>
        /// <param name="avglistGroup"></param>
        /// <param name="areaNameList"></param>
        /// <returns></returns>
        private async Task<List<AreaScore>> NumberScoring(List<EvaluationRules> EvaluationRuless, Guid columnId, int? rankingOrder, List<AreaAvg> avglistGroup, List<AreaScore> areaNameList)
        {
            //获取子表数据
            var rules = EvaluationRuless.Where(x => x.EvaluationRulesColumnId == columnId).Select(x => new { x.EvaluationRulesScoringType, x.EvaluationRulesScore }).FirstOrDefault();
            //获取满分分数            
            var columnInfo = await dbContext.EvaluationColumns.Where(x => x.EvaluationColumnId == columnId).FirstOrDefaultAsync();
            var fullMark = columnInfo.EvaluationColumnScore;
            if (fullMark == null)
            {
                fullMark = await dbContext.EvaluationColumns.Where(x => x.EvaluationColumnId == columnInfo.EvaluationColumnParentId).Select(x => x.EvaluationColumnScore).FirstOrDefaultAsync();
            }
            foreach (var alg in avglistGroup)
            {
                //当数量为0时，说明没数据，不加分也不扣分

                var model = areaNameList.Where(x => x.areaId == alg.areaId).FirstOrDefault();
                model.fullMark = fullMark;
                if (rules != null)
                {
                    //判断是加分还是减分,0加分 1减分
                    if (rules.EvaluationRulesScoringType == 0)
                    {
                        model.score = model.score + (alg.avg * rules.EvaluationRulesScore);
                        model.deductMarks = model.maxScore - model.score;
                                              
                        if (model.score>model.maxScore) {
                            model.deductMarks = 0;
                            model.score = model.maxScore;
                        }
                        if (model.deductMarks != 0)
                        {
                            //扣分原因
                            model.reason = alg.reason;
                        }
                    }
                    else
                    {
                        model.score = model.score - (alg.avg * rules.EvaluationRulesScore);
                        if (model.score < 0)
                        {
                            model.score = 0;
                        }
                    }

                   
                }

            }

            foreach (var a in areaNameList)
            {
                //当没有扣分时，分数等于空或零直接赋予满分
                if ((!a.deductMarks.HasValue || a.deductMarks == 0) && (!a.score.HasValue || a.score == 0))
                {
                    a.score = fullMark;
                    a.fullMark = fullMark;
                }
            }
            return areaNameList;

        }
        
        /// <summary>
        /// 限值计分
        /// </summary>
        /// <param name="columnId"></param>
        /// <param name="rankingOrder"></param>
        /// <param name="listGroup"></param>
        /// <param name="areaNameList"></param>
        /// <returns></returns>
        private async Task<List<AreaScore>> LimitScoring(List<EvaluationRules> EvaluationRuless, Guid columnId, int? rankingOrder, List<AreaAvg> listGroup, List<AreaScore> areaNameList, int? dateIndex = null, string dateName = null,string column=null) {
            //获取子表数据
            var rules = EvaluationRuless.Where(x => x.EvaluationRulesColumnId == columnId).Select(x => new { x.EvaluationRulesScoringType, x.EvaluationRulesLowerLimit, x.EvaluationRulesUpperLimit, x.EvaluationRulesScore }).ToList();
            //获取满分分数           
            var columnInfo = await dbContext.EvaluationColumns.Where(x => x.EvaluationColumnId == columnId).FirstOrDefaultAsync();
            var fullMark = columnInfo.EvaluationColumnScore;
            if (fullMark== null) {
                fullMark = await dbContext.EvaluationColumns.Where(x => x.EvaluationColumnId == columnInfo.EvaluationColumnParentId).Select(x => x.EvaluationColumnScore).FirstOrDefaultAsync();
            }
            foreach (var alg in listGroup)
            {
                //extend为2时，说明不需要扣分；为3时,说明限值单位不为%，avg不需要乘100匹配限值
                var rulesInfo = rules.Where(x => x.EvaluationRulesLowerLimit <= (alg.avg * 100) && x.EvaluationRulesUpperLimit > (alg.avg * 100)).Select(x => new { x.EvaluationRulesScoringType, x.EvaluationRulesScore }).FirstOrDefault();
                if (alg.extend == 3)
                {
                    rulesInfo = rules.Where(x => x.EvaluationRulesLowerLimit <= alg.avg  && x.EvaluationRulesUpperLimit > alg.avg).Select(x => new { x.EvaluationRulesScoringType, x.EvaluationRulesScore }).FirstOrDefault();
                }                                                  
                var model = areaNameList.Where(x => x.areaId == alg.areaId).FirstOrDefault();
                model.fullMark = fullMark;
                //没有符合的限值范围就不扣分
                if (rulesInfo != null)
                {
                    decimal? reasonScore = 0M;
                    //判断是加分还是减分,0加分 1减分
                    if (rulesInfo.EvaluationRulesScoringType == 0)
                    {
                        model.score = model.score + rulesInfo.EvaluationRulesScore;
                    }
                    else
                    {
                        //model.score = model.score - rulesInfo.EvaluationRulesScore;
                        reasonScore= rulesInfo.EvaluationRulesScore;
                        model.deductMarks = (model.deductMarks ?? 0) + rulesInfo.EvaluationRulesScore;
                        model.score = model.fullMark - model.deductMarks;
                        if (model.score <= 0)
                        {
                            reasonScore = reasonScore + model.score;
                            model.deductMarks = model.maxScore;
                            model.score = 0;
                        }
                    }
                    //生成扣分原因
                    if (rulesInfo.EvaluationRulesScore.HasValue && rulesInfo.EvaluationRulesScore != 0)
                    {
                        var value = ((alg.avg??0)*100).ToString("0.0#")+"%";
                        if (alg.extend == 3) {
                            value = (alg.avg ?? 0).ToString("0.0#");
                        }
                        var reason= GetDeductMarksReason(reasonScore, value, rulesInfo.EvaluationRulesScoringType, dateIndex, dateName);
                        //如果传了扣分标准过来，就直接加上
                        if (!string.IsNullOrEmpty(column))
                        {
                            reason = column + "(" + reason + ")";
                        }

                        if (string.IsNullOrEmpty(model.reason))
                        {
                            model.reason = reason;
                        }
                        else
                        {
                            model.reason += ";" + reason;
                        }
                    }
                }
            }
            foreach (var a in areaNameList)
            {
                //当没有扣分时，分数等于空或零直接赋予满分
                if ((!a.deductMarks.HasValue || a.deductMarks == 0) && (!a.score.HasValue || a.score == 0))
                {
                    a.score = fullMark;
                    a.fullMark = fullMark;
                }
            }
            return areaNameList;
        }

        /// <summary>
        /// 违法纠正限值计算专用
        /// </summary>
        /// <param name="columnId"></param>
        /// <param name="rankingOrder"></param>
        /// <param name="listGroup"></param>
        /// <param name="areaNameList"></param>
        /// <returns></returns>
        private async Task<List<AreaScore>> LawEnforcementLimitScoring(List<EvaluationRules> EvaluationRuless, Guid columnId, int? rankingOrder, List<AreaAvg> listGroup, List<AreaScore> areaNameList, int? dateIndex = null, string dateName = null, string column = null)
        {
            //获取子表数据
            var rules = EvaluationRuless.Where(x => x.EvaluationRulesColumnId == columnId).Select(x => new { x.EvaluationRulesScoringType, x.EvaluationRulesLowerLimit, x.EvaluationRulesUpperLimit, x.EvaluationRulesScore }).FirstOrDefault();
            //获取满分分数
            var fullMark = await dbContext.EvaluationColumns.Where(x => x.EvaluationColumnId == columnId).Select(x => x.EvaluationColumnScore).FirstOrDefaultAsync();
            foreach (var alg in listGroup)
            {
                var Score = 0;
                if (alg.avg > rules.EvaluationRulesLowerLimit && alg.avg <= rules.EvaluationRulesUpperLimit) {
                    Score = 3;//计算公式有问题，先暂时设置个数字
                }
                if (alg.avg < 0) {
                    Score = 6;
                }
                var model = areaNameList.Where(x => x.areaId == alg.areaId).FirstOrDefault();
                model.fullMark = fullMark;
                if (rules != null)
                {
                    var reasonScore = 0M;
                    //判断是加分还是减分,0加分 1减分
                    if (rules.EvaluationRulesScoringType == 0)
                    {
                        model.score = model.score + Score;
                    }
                    else
                    {
                        //model.score = model.score - Score;
                        model.deductMarks = (model.deductMarks ?? 0) + Score;
                        reasonScore = Score;
                        model.score = model.fullMark - model.deductMarks;
                        if (model.score < 0)
                        {
                            model.deductMarks = model.maxScore;
                            //获取真实扣分量
                            reasonScore = reasonScore + model.score??0;
                            model.score = 0;
                        }
                    }
                    //生成扣分原因
                    if (Score != 0)
                    {
                        var value = (alg.avg ?? 0).ToString("0.0#") + "%";
                        
                        var reason = GetDeductMarksReason(reasonScore, value, rules.EvaluationRulesScoringType, dateIndex, dateName);


                        if (string.IsNullOrEmpty(model.reason))
                        {
                            model.reason = reason;
                        }
                        else
                        {
                            model.reason += ";" + reason;
                        }
                    }
                }
            }
            foreach (var a in areaNameList)
            {
                //当没有扣分时，分数等于空或零直接赋予满分
                if ((!a.deductMarks.HasValue || a.deductMarks == 0) && (!a.score.HasValue || a.score == 0))
                {
                    a.score = fullMark;
                    a.fullMark = fullMark;
                }
            }
            return areaNameList;
        }
        /// <summary>
        /// 生成扣分原因
        /// </summary>
        /// <param name="areaScore">区域分数列表</param>
        /// <param name="sortOrder">排序编号</param>
        /// <param name="type">0加分1减分</param>
        /// <param name="rankingOrder">排序类型0正序 1倒序</param>
        /// <returns></returns>
        private string GetDeductMarksReason( decimal? deductMarks, string reasonName,int? type,  int? dateIndex=null,string dateName=null) {
            var reason = "";
            var typeStr = "扣";
            if (type == 0) typeStr = "加";
            var dateStr = "";
            if (dateIndex == null)
            {
                dateStr = dateName;
            }
            else {
                dateStr = "第" + dateIndex + "个" + dateName;
            }
           
            reason = dateStr + "：" + reasonName + "，"+ typeStr + deductMarks.Value.ToString("0.0#") + "分";
           
            return reason;
        }
        ///// <summary>
        ///// 获取评分规则主表
        ///// </summary>
        ///// <returns></returns>
        //private List<EvaluationColumn> GetEvaluationColumns() {
        //    var Cache = _cache.Get<List<EvaluationColumn>>(ColumnCacheKey);
        //    if (Cache == null)
        //    {

        //        List<EvaluationColumn> ColumnList = new List<EvaluationColumn>();
        //        ColumnList = dbContext.EvaluationColumns.ToList();
        //        _cache.Set(ColumnCacheKey, ColumnList);
        //        return ColumnList;
        //    }

        //    return Cache;
        //}
        ///// <summary>
        ///// 获取评分规则子表
        ///// </summary>
        ///// <returns></returns>
        //private async Task<List<EvaluationRules>> GetEvaluationRules()
        //{
        //    var Cache = _cache.Get<List<EvaluationRules>>(RuleCacheKey);
        //    if (Cache == null)
        //    {
        //        var RuleList =await dbContext.EvaluationRuless.ToListAsync();
        //        Cache = _cache.Set(RuleCacheKey, RuleList);
        //        return RuleList;
        //    }
        //    return Cache;
        //}
        /// <summary>
        /// 评分返回主体
        /// </summary>
        public class ScoreReturn {
            /// <summary>
            /// 标识
            /// </summary>
            public string code { get; set; }
            /// <summary>
            /// 序号
            /// </summary>
            public string index { get; set; }
            /// <summary>
            /// 各区域评分
            /// </summary>
            public List<AreaScore> AreaScores { get; set; }
        }
        /// <summary>
        /// 区域分数
        /// </summary>
        public class AreaScore {
          
            /// <summary>
            /// 区域Id
            /// </summary>
            public Guid areaId { get; set; }
            /// <summary>
            /// 区域名称
            /// </summary>
            public string areaName { get; set; }
            /// <summary>
            /// 分数
            /// </summary>
            public decimal? score { get; set; }
            /// <summary>
            /// 满分分值
            /// </summary>
            public decimal? fullMark { get; set; }
            /// <summary>
            /// 扣分,负数时为加分
            /// </summary>
            public decimal? deductMarks{ get; set; }
            /// <summary>
            /// 扣分原因
            /// </summary>
            public string reason { get; set; }
            /// <summary>
            /// 得分率
            /// </summary>
            public decimal? scoringRate { get; set; }
            /// <summary>
            /// 加分最高分数
            /// </summary>
            [JsonIgnore]
            public decimal? maxScore { get; set; }
        }
        /// <summary>
        /// 区域数量
        /// </summary>
        public class AreaCount {
            /// <summary>
            /// 区域Id
            /// </summary>
            public Guid areaId { get; set; }
            /// <summary>
            /// 区域名称
            /// </summary>
            public string areaName { get; set; }
            public int? count { get; set; }
        }
        /// <summary>
        /// 区域均值
        /// </summary>
        public class AreaAvg
        {
            /// <summary>
            /// 区域Id
            /// </summary>
            public Guid areaId { get; set; }
            /// <summary>
            /// 区域名称
            /// </summary>
            public string areaName { get; set; }
            public decimal? avg { get; set; }
            /// <summary>
            /// 为2时，说明不需要扣分；为3时,说明限值单位不为%，avg不需要乘100匹配限值
            /// </summary>
            public int? extend { get; set; }
            /// <summary>
            /// 扣分原因
            /// </summary>
            public string reason { get; set; }
            /// <summary>
            /// 多个扣分原因
            /// </summary>
            public List<string> reasonList { get; set; }
        }
        #endregion


        #region 各区县总分计算
        public async Task<BackParameter> GetTotalScore(DateTime startDate, DateTime endDate) {
            using (var db = new NingBoServeContext())
            {
                var EvaluationColumns = db.EvaluationColumns.ToList();
                var EvaluationRuless = db.EvaluationRuless.ToList();
                BackParameter BP = new BackParameter();
                List<ScoreReturn> ScoreList = new List<ScoreReturn>();
                List<AreaScore> total = new List<AreaScore>();
                //获取所有code
                var codeList = await db.EvaluationColumns.Where(x=>x.EvaluationColumnCode!=null).Select(x => x.EvaluationColumnCode).ToListAsync();
                //去重
                codeList = codeList.Distinct().ToList();
                ////满分
                //var fullMark = await db.EvaluationColumns.Where(x=>x.EvaluationColumnCode==null).SumAsync(x => x.EvaluationColumnScore);
                foreach (var acode in codeList)
                {
                    //获取单模块评分列表
                    var score = await GetDeductMarksDetail(acode, startDate, endDate, EvaluationColumns, EvaluationRuless);
                    if (score.State == false) {
                        BP.State = false;
                        BP.Back = score.Back;
                        return BP;
                    }
                    ScoreList = (List<ScoreReturn>)score.Back;
                    foreach (var a in ScoreList)
                    {
                        foreach (var aas in a.AreaScores)
                        {
                            //过滤掉前湾新区和高新区
                            if (aas.areaName != "前湾新区" && aas.areaName != "高新区")
                            {
                                var info = total.Where(x => x.areaId == aas.areaId).FirstOrDefault();
                                if (info == null)
                                {
                                    //如果列表里没有该区县则新增一个
                                    AreaScore newAS = new AreaScore();
                                    newAS.areaId = aas.areaId;
                                    newAS.areaName = aas.areaName;
                                    newAS.score = decimal.Parse((aas.score ?? 0).ToString("0.0#"));
                                    newAS.fullMark = decimal.Parse((aas.fullMark ?? 0).ToString("0.0#"));
                                    total.Add(newAS);
                                }
                                else
                                {
                                    info.score += decimal.Parse((aas.score ?? 0).ToString("0.0#"));
                                    info.fullMark += decimal.Parse((aas.fullMark ?? 0).ToString("0.0#"));
                                }
                            }
                        }
                    }               
                }
                total = total.OrderByDescending(x => x.score).ToList();

                //获取扣分和得分率
                foreach (var atotal in total)
                {
                    atotal.deductMarks = -(atotal.fullMark - atotal.score);
                    atotal.scoringRate = decimal.Parse(((atotal.score.Value / atotal.fullMark.Value) * 100).ToString("0.0#"));
                }


                BP.Back = total.OrderByDescending(x=>x.scoringRate);
                return BP;
            }
        }
        /// <summary>
        /// 获取扣分详情
        /// </summary>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <param name="areaId"></param>
        /// <returns></returns>
        public async Task<BackParameter> GetPointsForDetailsDal(DateTime startDate, DateTime endDate,Guid areaId)
        {
            using (var db = new NingBoServeContext())
            {
                var EvaluationColumns = db.EvaluationColumns.ToList();
                var EvaluationRuless = db.EvaluationRuless.ToList();
                BackParameter BP = new BackParameter();
                List<ScoreReturn> ScoreList = new List<ScoreReturn>();
                List<PointsForDetailsReturn> pointsForDetailsList = new List<PointsForDetailsReturn>();
                //获取所有code
                var codeList = await db.EvaluationColumns.Where(x => x.EvaluationColumnCode != null).Select(x => x.EvaluationColumnCode).ToListAsync();
                //去重
                codeList = codeList.Distinct().ToList();
               
                foreach (var acode in codeList)
                {
                    //二级指标详情
                    var secondInfo = await db.EvaluationColumns.Where(x => x.EvaluationColumnCode == acode && x.EvaluationColumnIndex == null).FirstOrDefaultAsync();
                    //获取二级指标
                    var secondTarget = secondInfo.EvaluationColumnColumn;
                    //获取一级指标
                    var firstTarget = await db.EvaluationColumns.Where(x => x.EvaluationColumnId == secondInfo.EvaluationColumnParentId).Select(x => x.EvaluationColumnColumn).FirstOrDefaultAsync();
                    if (acode == "PlusminusGrade")
                    {//当模块为加减分时，显示的加减分原因获取方式不同
                        var plusminusGradeList = await db.PlusminusGrades.Where(x => x.PlusminusGradeEndTime >= startDate && x.PlusminusGradeEndTime < endDate && x.PlusminusGradeAreaId == areaId).ToListAsync();
                      
                        foreach (var apgList in plusminusGradeList) {
                            var info = pointsForDetailsList.Where(x => x.firstTarget == firstTarget && x.secondTarget == GetStrFromType((int)apgList.PlusminusGradeType)).FirstOrDefault();
                            if (info == null)
                                {
                                    //如果列表里没有该区县则新增一个
                                    PointsForDetailsReturn pointsForDetails = new PointsForDetailsReturn();
                                    pointsForDetails.firstTarget = firstTarget;
                                    pointsForDetails.secondTarget = GetStrFromType((int)apgList.PlusminusGradeType);
                                if (apgList.PlusminusGradeIsAdd == 1)
                                {
                                    pointsForDetails.deductMarks = decimal.Parse(apgList.PlusminusGradeScore.ToString("0.0#"));
                                }
                                else {
                                    pointsForDetails.deductMarks = -decimal.Parse(apgList.PlusminusGradeScore.ToString("0.0#"));
                                }
                                //加分最多不超过15分
                                if (pointsForDetails.deductMarks > 15) {
                                    pointsForDetails.deductMarks = 15;
                                }


                                    if (string.IsNullOrEmpty(pointsForDetails.reason))
                                    {
                                        pointsForDetails.reason = apgList.PlusminusGradeCause;
                                    }
                                    else
                                    {
                                        pointsForDetails.reason += "；" + apgList.PlusminusGradeCause;
                                    }

                                    pointsForDetailsList.Add(pointsForDetails);

                                }
                                else
                                {
                                if (apgList.PlusminusGradeIsAdd == 1)
                                {
                                    info.deductMarks += decimal.Parse(apgList.PlusminusGradeScore.ToString("0.0#"));
                                }
                                else {
                                    info.deductMarks += (-decimal.Parse(apgList.PlusminusGradeScore.ToString("0.0#")));
                                }
                                //加分最多不超过15分
                                if (info.deductMarks > 15)
                                {
                                    info.deductMarks = 15;
                                }
                                if (string.IsNullOrEmpty(info.reason))
                                    {
                                        info.reason = apgList.PlusminusGradeCause;
                                    }
                                    else
                                    {
                                        info.reason += "；" + apgList.PlusminusGradeCause;
                                    }
                                }
                            
                        }

                    }
                    else
                    {
                      
                        //获取单模块评分列表
                        var score = await GetDeductMarksDetail(acode, startDate, endDate, EvaluationColumns, EvaluationRuless);
                        if (score.State == false)
                        {
                            BP.State = false;
                            BP.Back = score.Back;
                            return BP;
                        }
                        ScoreList = (List<ScoreReturn>)score.Back;
                        foreach (var a in ScoreList)
                        {

                            //根据区域Id筛选区域
                            var aas = a.AreaScores.Where(x => x.areaId == areaId).FirstOrDefault();
                            var info = pointsForDetailsList.Where(x => x.firstTarget == firstTarget && x.secondTarget == secondTarget).FirstOrDefault();
                            //只有当有加分减分信息的时候才会显示
                            if (aas.deductMarks.HasValue && aas.deductMarks != 0)
                            {
                                if (info == null)
                                {
                                    //如果列表里没有该区县则新增一个
                                    PointsForDetailsReturn pointsForDetails = new PointsForDetailsReturn();
                                    pointsForDetails.firstTarget = firstTarget;
                                    pointsForDetails.secondTarget = secondTarget;
                                    pointsForDetails.deductMarks = -decimal.Parse((aas.deductMarks ?? 0).ToString("0.0#"));
                                    pointsForDetails.maxScore = secondInfo.EvaluationColumnScore;//二级指标总分


                                    if (string.IsNullOrEmpty(pointsForDetails.reason))
                                    {
                                        pointsForDetails.reason = aas.reason;
                                    }
                                    else
                                    {
                                        pointsForDetails.reason += "；" + aas.reason;
                                    }

                                    pointsForDetailsList.Add(pointsForDetails);

                                }
                                else
                                {
                                    info.deductMarks += (-aas.deductMarks) ?? 0;
                                    if (string.IsNullOrEmpty(info.reason))
                                    {
                                        info.reason = aas.reason;
                                    }
                                    else
                                    {
                                        info.reason += "；" + aas.reason;
                                    }
                                }
                            }
                        }
                    }
                }
               


                BP.Back = pointsForDetailsList.OrderBy(x=>x.firstTarget).ThenBy(x=>x.secondTarget);
                return BP;
            }
        }

        public static string GetStrFromType(int type) {
            switch (type) {
                case 0:
                    return "优化创新评估值";
                case 1:
                    return "部、省、市、判员评估值";
                case 2:
                    return "典型案例录用和大案要案查处值";
                case 3:
                    return "执法机构规范化建设值";
                case 4:
                    return "执法干部违纪案件数";
                case 5:
                    return "有奖举报案件数";
                case 6:
                    return "执法大练兵评估值";
                case 7:
                    return "行政处罚争议案件数";
                default:
                    return "";
                    
            }
        }
        #endregion
        /// <summary>
        /// 扣分详情返回
        /// </summary>
        public class PointsForDetailsReturn
        {
            /// <summary>
            /// 一级指标
            /// </summary>
            public string firstTarget { get; set; }
            /// <summary>
            /// 二级指标
            /// </summary>
            public string secondTarget { get; set; }
            /// <summary>
            /// 总分
            /// </summary>
            public decimal? maxScore { get; set; }
            /// <summary>
            /// 扣分
            /// </summary>
            public decimal? deductMarks { get; set; }
            /// <summary>
            /// 原因
            /// </summary>
            public string reason { get; set; }
        }

        /// <summary>
        /// 树状DTO
        /// </summary>
        public class GetEvaluationTreeDTO:TreeModel {
            ///<summary>
            ///栏目
            ///</summary> 
            public string column { get; set; }
            ///<summary>
            ///责任处室id
            ///</summary> 
            public Guid? officeId { get; set; }
            ///<summary>
            ///填报人信息
            ///</summary> 
            public string informant { get; set; }
            ///<summary>
            ///备注
            ///</summary> 
            public string remark { get; set; }
            ///<summary>
            ///总分
            ///</summary> 
            public decimal? score { get; set; }
            ///<summary>
            ///创建时间
            ///</summary> 
            public DateTime? createTime { get; set; }
            ///<summary>
            ///创建人
            ///</summary> 
            public string createUser { get; set; }
            ///<summary>
            ///创建人id
            ///</summary> 
            public Guid createId { get; set; }
            ///<summary>
            ///更新时间
            ///</summary> 
            public DateTime? updateTime { get; set; }
            ///<summary>
            ///修改人
            ///</summary> 
            public string updateUser { get; set; }
            ///<summary>
            ///修改人id
            ///</summary> 
            public Guid? updateId { get; set; }
            /// <summary>
            /// 计算维度（0月统计。1季度统计，2半年统计3年度统计）
            /// </summary>
            public int? calculatedDimension { get; set; }
            /// <summary>
            /// 评估值计算方式（例：问题率 = 服务治理抽查发现问题数/当年服务企业数）（预留）
            /// </summary>
            public string calculation { get; set; }
            /// <summary>
            /// 计算类型（0排名计分，1数量计分,2限值计分,3历史数据对比）
            /// </summary>
            public int? calculationType { get; set; }
            /// <summary>
            /// 排名顺序（0正序，1倒序）
            /// </summary>
            public int? rankingOrder { get; set; }
            /// <summary>
            /// 标识
            /// </summary>
            public string code { get; set; }
            /// <summary>
            /// 序号
            /// </summary>
            public string index { get; set; }
            /// <summary>
            /// 子表数据
            /// </summary>
            public object detail { get; set; }
        }
        /// <summary>
        /// 
        /// </summary>
        public class BackParameter
        {
            /// <summary>
            /// 返回状态，true成功，false失败
            /// </summary>
            public bool State { get; set; } = true;
            /// <summary>
            /// 返回内容
            /// </summary>
             public object Back { get; set; }
            /// <summary>
            /// 返回总条数
            /// </summary>
            public int? Count { get; set; }
        }
    }
}
