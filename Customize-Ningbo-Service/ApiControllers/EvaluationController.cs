using Customize_Ningbo_Service.Models.DataModels;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ustomize_Ningbo_Service.ApiControllers;

namespace Customize_Ningbo_Service.ApiControllers
{
    /// <summary>
    /// 行政执法履职量化评估规则
    /// </summary>
    public class EvaluationController : ApiController
    {
        private readonly IWebHostEnvironment hostingEnvironment;
        DAL.EvaluationDal EvaluationDal;
        private readonly IMemoryCache _cache;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="dbContext"></param>
        public EvaluationController(IWebHostEnvironment environment, NingBoServeContext dbContext, IMemoryCache cache)
        {
            hostingEnvironment = environment;
            EvaluationDal = new DAL.EvaluationDal(dbContext, cache);
            _cache = cache;
        }



        /// <summary>
        ///  获取规则列表
        /// </summary>
        /// <param name="json">
        /// 传入参数
        /// {
        /// <br/>"pageIndex":0,
        /// <br/>"pageSize":10
        /// }
        /// </param>
        /// <returns>
        ///返回参数
        ///	{ "State":"true"//返回状态, "Back" //返回内容，可调用接口查看，字段注释参照新增修改接口，level表示深度}
        /// </returns>
        [HttpPost]
        public async Task<object> GetEvaluationTreeList(JObject json)
        {
            return await EvaluationDal.GetEvaluationTreeList(json);
        }

        /// <summary>
        ///  新增修改行政执法履职量化评估规则
        /// </summary>
        /// <param name="json">
        /// {
        /// <br/>"rowState":"add",//"add"或者"upd"
        /// <br/>"userId":"4E920FF6-2AC3-47E9-B15D-EC2099030035",//用户id
        /// <br/>"user":"xxx",//用户姓名,
        /// <br/>"id":"11875B11-8A78-427C-BB94-11D3528A0832",//id
        /// <br/>"column":"栏目",//栏目
        /// <br/>"parentId":"7489C573-EBEC-4864-B04F-05585E59F229",//父id
        /// <br/>"officeId":"50CCEA71-EDE3-4652-BCA1-A9535672674C",//责任处置室Id
        /// <br/>"informant":"区县",//填报人信息
        /// <br/>"remark":"备注",//备注
        /// <br/>"score":10,//总分
        /// <br/>"code":"",//标识
        /// <br/>"index":1,//序号
        /// <br/>"calculationType":0,//计算类型（0排名计分，1数量计分,2限值计分,3历史数据对比）
        /// <br/>"calculation":"问题率 = 服务治理抽查发现问题数/当年服务企业数",评估值计算方式（例：问题率 = 服务治理抽查发现问题数/当年服务企业数）（预留）
        /// <br/>"rankingOrder":0,//排名顺序（0正序，1倒序）
        /// <br/>"calculatedDimension":0,//计算维度（0月统计。1季度统计，2半年统计3年度统计）
        /// <br/>"detail":[{
        /// <br/>"id":"0881F5D5-4797-478A-B301-B26FD2436767",//评估规则库记录id
        /// <br/>"scoringType":0,//计分类型（0加分，1减分）
        /// <br/>"ranking":0,//排名位置（排名名次）
        /// <br/>"upperLimit":1.8,//计分上限(不包含)
        /// <br/>"lowerLimit":1.1,//计分下限(包含)
        /// <br/>"code":"类型1",//规则所属类型（因为无法定制化，所以程序中限定）
        /// <br/>"score":1,//扣分，加分具体分值
        /// <br/>"historyType":0,//历史数据计算类型（0均值，1合计，2最大值）
        /// <br/>"historyDuration":0,//历史数据计算时长
        /// <br/>"historyDurationType":0,//历史数据计算时长类型（0分钟，1小时，2日，3月，4年）
        /// <br/>"historyCalculation":"问题率 = 服务治理抽查发现问题数/当年服务企业数"//历史比较值计算方式（例：问题率 = 服务治理抽查发现问题数/当年服务企业数）（预留）
        /// <br/>}]
        /// 
        /// }
        /// </param>
        /// <returns>
        /// {true/错误信息}
        /// </returns>
        [HttpPost]
        public async Task<object> AddOrUpdateEvaluation(JObject json)
        {
            return await EvaluationDal.AddOrUpdateEvaluation(json);
        }
        /// <summary>
        /// 获取各模块评分
        /// </summary>
        /// <param name="json">
        /// 传入参数{
        /// "code":"SpecialProblem",//模块标识
        /// "startDate":"2022-1-1",//季度开始时间
        /// "endDate":"2022-4-1"//季度结束时间往后一天
        /// }
        /// </param>
        /// <returns></returns>
        [HttpPost]
        public async Task<object> GetDeductMarksDetail(JObject json)
        {
            dynamic j = json;
            string code = j.code;
            DateTime startDate = j.startDate;
            DateTime endDate = j.endDate;
            using (var db = new NingBoServeContext())
            {
                var EvaluationColumns = db.EvaluationColumns.ToList();
                var EvaluationRuless = db.EvaluationRuless.ToList();
                return await EvaluationDal.GetDeductMarksDetail(code, startDate, endDate, EvaluationColumns, EvaluationRuless);
            }
               
        }
        /// <summary>
        /// 获取各区县总评分
        /// </summary>
        /// <param name="json">
        /// 传入参数{
        /// "startDate":"2022-1-1",//季度开始时间
        /// "endDate":"2022-4-1"//季度结束时间往后一天
        /// }
        /// </param>
        /// <returns></returns>
        [HttpPost]
        public async Task<object> GetTotalScore(JObject json)
        {
            dynamic j = json;
            DateTime startDate = j.startDate;
            DateTime endDate = j.endDate;
            return await EvaluationDal.GetTotalScore(startDate, endDate);

        }

        /// <summary>
        /// 获取某个区县扣分详情
        /// </summary>
        /// <param name="json">
        /// 传入参数{
        /// "startDate":"2022-1-1",//季度开始时间
        /// "endDate":"2022-4-1",//季度结束时间往后一天
        /// "areaId":"guid"  //区县Id
        /// }
        /// </param>
        /// <returns></returns>
        [HttpPost]
        public async Task<object> GetPointsForDetails(JObject json)
        {
            dynamic j = json;
            DateTime startDate = j.startDate;
            DateTime endDate = j.endDate;
            Guid areaId=j.areaId;
            return await EvaluationDal.GetPointsForDetailsDal(startDate, endDate,areaId);

        }

    }
}
