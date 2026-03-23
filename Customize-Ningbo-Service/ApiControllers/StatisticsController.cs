using Customize_Ningbo_Service.Models.DataModels;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ustomize_Ningbo_Service.ApiControllers;

namespace Customize_Ningbo_Service.ApiControllers
{
    public class StatisticsController : ApiController
    {
        private readonly IWebHostEnvironment hostingEnvironment;
        DAL.StatisticsDal statisticsDal;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="dbContext"></param>
        public StatisticsController(IWebHostEnvironment environment, NingBoServeContext dbContext)
        {
            hostingEnvironment = environment;
            statisticsDal = new DAL.StatisticsDal(dbContext);
        }
        /// <summary>
        /// 典型案例
        /// 旧算法已弃用
        /// </summary>
        /// <param name="json">
        /// 旧算法已弃用
        ///  请求参数：{year:年份，type：（1:特别赋分3: 典型案例），officeId：处室id,userNameKey:用户关键字，startTime：开始时间，endTime：结束时间,pageIndex:页码，pageSize：页数}
        ///  <br/>
        /// 返回参数：<br/> [{
        /// <br/>   "UserName": "余维波",//用户名
        /// <br/>     "UserId": "cf8780ca-1076-950e-27fb-078ef09f504c",//用户id
        /// <br/>    "OfficeId": "fe0342b2-1de2-7dbd-1975-51e95b2b8ce3",//处室id
        /// <br/>    "OfficeName": "稽查督查处",//处室名
        /// <br/>    "targetsNumber": null,//目标数
        /// <br/>     "monGourp": [//月分组
        /// <br/> {
        /// <br/> time //年+月份，字符串
        /// <br/>  count//单月数量
        /// <br/> }],
        /// <br/>   "total": 0
        /// <br/>     }]
        /// <br/>}
        /// </param>
        /// <returns>
        /// {true/错误信息}
        /// </returns>
        [HttpPost]
        public async Task<object> GetTypicalCaseStatistics(JObject json)
        {
            return await statisticsDal.GetTypicalCaseStatistics(json);

        }
        /// <summary>
        /// 典型案例（1特别赋分， 3，典型案例，4直查案件，通过type进行数据区分）
        /// </summary>
        /// <param name="json">
        ///  请求参数：{year:年份，type：（1:特别赋分3: 典型案例，4：直查案件），officeId：处室id,userNameKey:用户关键字，startTime：开始时间，endTime：结束时间,pageIndex:页码，pageSize：页数}
        ///  <br/>
        /// 返回参数：<br/>{
        /// <br/>   "list": [{
        /// <br/>   "UserName": "余维波",//用户名
        /// <br/>     "UserId": "cf8780ca-1076-950e-27fb-078ef09f504c",//用户id
        /// <br/>    "OfficeId": "fe0342b2-1de2-7dbd-1975-51e95b2b8ce3",//处室id
        /// <br/>    "OfficeName": "稽查督查处",//处室名
        /// <br/>    "targetsNumber": null,//目标数
        /// <br/>     "monGourp": [//月分组
        /// <br/> {
        /// <br/> time //年+月份，字符串
        /// <br/>  count//单月数量
        /// <br/> }],
        /// <br/>   "total": 0
        /// <br/>     }],
        /// <br/> "count": 5//记录数
        /// <br/>}
        /// </param>
        /// <returns>
        /// {true/错误信息}
        /// </returns>
        [HttpPost]
        public async Task<object> GetTypicalCaseStatisticsNew(JObject json)
        {
            return await statisticsDal.GetTypicalCaseStatisticsNew(json);
        }

        /// <summary>
        /// 处室专项行动总汇
        /// </summary>
        /// <param name="json">
        ///  请求参数：{year:年份，groupOfficeId：处室id,groupId:分组id，startTime：开始时间，endTime：结束时间,pageIndex:页码，pageSize：页数}
        ///  <br/>
        /// 返回参数：<br/> {
        /// <br/>  "title":[//专项行动标题列表
        /// <br/> {
        /// <br/>      "name":"信访线索案件查处（每组每月2家以上）",//专项行动名称
        /// <br/>      "id":"83d00cd7-0361-5abc-d883-3f74c2cb9086"//专项行动id
        /// <br/>    }
        /// <br/> ],
        /// <br/> "list":[
        /// <br/>      {
        /// <br/>         "actionGroupTeamId":"b826065e-7aee-94fa-fabd-2de49e4bba53",//专项行动组别id
        /// <br/>         "actionGroupTeamName":null,//专项行动组别名称
        /// <br/> "office":[//组别下的处室列表
        /// <br/>          {
        /// <br/>               "officeId":"c411aa91-eef9-a622-c652-a9f889828bcc",//处室id
        /// <br/>         "offName":null,//处室名称
        /// <br/>        "officeScoreTarget":400,//处室目标分
        /// <br/>         "specialActionInfo":[//单处室得分列表
        /// <br/>             {
        /// <br/>                 "classPlanId":"687dc02e-8a6c-777c-f714-aec4e04e7667",//专项行动id
        /// <br/>                "classPlanName":"量化评估及下沉执法帮扶１",//专项行动名称
        /// <br/>                "scoreReality":400//专项行动得分
        /// <br/>   }
        /// <br/>         ],
        /// <br/>               "totalScore":400//阶段性合计得分
        /// <br/>   }
        /// <br/>       ]
        /// <br/>  }
        /// <br/>  ],
        /// <br/>   "count":4//记录数
        /// <br/>   }
        /// </param>
        /// <returns></returns>
        [HttpPost]
        public object GetSpecialActionStatistics(JObject json)
        {
            return statisticsDal.GetSpecialActionStatistics(json);
        }

        /// <summary>
        /// 个人总汇（type：2（环境问题））
        /// </summary>
        /// <param name="json">
        ///  请求参数：{year:年份，type：（2:环境问题），groupId:组别id，officeId：处室id,userId:用户id,userNameKey:用户关键字，startTime：开始时间，endTime：结束时间,pageIndex:页码，pageSize：页数}
        ///  <br/>
        /// 返回参数：<br/>{
        /// <br/>  "title":[//专项行动标题列表
        /// <br/> {
        /// <br/>      "name":"信访线索案件查处（每组每月2家以上）",//专项行动名称
        /// <br/>      "id":"83d00cd7-0361-5abc-d883-3f74c2cb9086"//专项行动id
        /// <br/>    }
        /// <br/> ],
        ///  <br/>  "list":[//数据列表
        ///  <br/>     {
        ///  <br/>       "actionGroupTeamId":"c702a52c-2690-6594-fde8-0ea1439412c3",//分组名称
        ///  <br/>         "actionGroupTeamName":"asasas",//分组名称
        ///  <br/>       "office":[//处室列表
        ///  <br/>       {
        ///  <br/>          "officeId":null,//关联处室id
        ///  <br/>           "offName":null,//关联处室名称
        ///  <br/>          "userInfo":[
        ///  <br/>             {
        ///  <br/>                 "userId":"cf8780ca-1076-950e-27fb-078ef09f504c",//关联用户id
        ///  <br/>                     "userName":null,//关联用户名称
        ///  <br/>                   "specialActionInfo":[
        ///  <br/>                    {
        ///  <br/>                           "classPlanId":"4bfe225a-b147-4fdb-413b-8105cb8d6aa9",//专项行动id
        ///  <br/>                            "classPlanName":null,//专项行动名称
        ///  <br/>                              "scoreReality":90//专项行动得分合计
        ///  <br/>  }
        ///  <br/>                       ],
        ///  <br/>                        "totalScore":90//阶段性合计
        ///  <br/> },
        ///  <br/>       ]
        ///  <br/> }
        ///  <br/>         ]
        ///  <br/>  }
        ///  <br/>  ],
        ///  <br/>   "count":3//数量
        ///  <br/>    }
        /// </param>
        /// <returns></returns>
        [HttpPost]
        public object GetActionProblemStatistics(JObject json)
        {
            return statisticsDal.GetActionProblemStatistics(json);
        }

        /// <summary>
        /// 获取量化评估数据
        /// </summary>
        /// <param name="json">
        ///  请求参数：{year:年份，groupId:组别id，groupOfficeId：处室id,userId:用户id,userNameKey:用户关键字，startTime：开始时间，endTime：结束时间,pageIndex:页码，pageSize：页数}
        ///  <br/>
        ///  <br/>  返回参数: [ {//组别分类
        ///  <br/>     "groupTeamId":"470385d1-d1f9-7e46-4458-65e52c268ac8",//组别id
        ///  <br/>     "groupTeamName":"第三组",//组别名称
        ///  <br/>       "office":[//组别下处室分组
        ///  <br/>    {
        ///  <br/>       "officeId":"fd916faa-20aa-787b-7910-43414f97a479",//处室id
        ///  <br/>              "officeName":"环境应急处",//处室名称
        ///  <br/>              "officeTarget":{//处室目标
        ///  <br/>           "officeId":"fd916faa-20aa-787b-7910-43414f97a479",
        ///  <br/>               "teamId":"470385d1-d1f9-7e46-4458-65e52c268ac8",
        ///  <br/>               "officeScoreTarget":400,//处室目标分
        ///  <br/>                "caseNum":0,//典型案例目标分
        ///  <br/>              "caseQuantity":0,//典型案例目标数
        ///  <br/>             "directCaseQuantity":2//直查案件目标数
        ///  <br/>      },
        ///  <br/>     "officeSpecialAction":160,//处室得分
        ///  <br/>    "officeCaseCount":1,//处室典型案例数
        ///  <br/>    "officeCaseNum":5,//处室典型案例得分
        ///  <br/>  "officeDirectCount":0,//直查案件数
        ///  <br/>  " officeDirectCaseNum":0,//直查案件得分
        ///  <br/>     "user":[//处室下用户列表
        ///  <br/>         {
        ///  <br/>             "userId":"cb6ee6f2-29fe-5a4f-40b2-aedf196b3169",//用户id
        ///  <br/>        "userName":"郑技科",//用户名称
        ///  <br/>            "userScoreNumber":162.5,//用户目标分
        ///  <br/>         "UserScore":20,//用户得分
        ///  <br/>        "userDirectNum":null,//用户直查案得分
        ///  <br/>         "userCaseNum":5,//用户典型案例得分
        ///  <br/>       "userSpecialNum":null//用户特别赋分
        ///  <br/>              }
        ///  <br/>            ]
        ///  <br/> }
        ///  <br/>  ]
        ///  <br/>  }
        ///  <br/> ]
        /// </param>
        /// <returns></returns>
        [HttpPost]
        public object GetQuantitativeAssessment(JObject json)
        {
            return statisticsDal.GetQuantitativeAssessment(json);
        }

        /// <summary>
        /// 按五类案件对环境执法处罚进行分组
        /// </summary>
        /// <param name="json">
        ///  请求参数：{year:年份，areaName：区域名称，areaId：区域id,pageIndex:页码，pageSize：页数}
        ///  <br/>
        ///  <br/>  返回参数:{
        ///  <br/> "list": [
        ///  <br/>   {
        ///  <br/>     "mon": "202201",//月份信息
        ///  <br/>    "caseList": [//案件类型清单
        ///  <br/>     {
        ///  <br/>      "caseType": 1,//案件类型
        ///  <br/>      "areaList": [
        ///  <br/>     {
        ///  <br/> "areaName": "ad",//区域名称
        ///  <br/>      "areaId": "80047805-4caf-4dbb-8df1-910b853bc443",//区域id
        ///  <br/>       "count": 1//案件数量
        ///  <br/>   }
        ///  <br/>      ]
        ///  <br/>   }
        ///  <br/>   ]
        ///  <br/>  }
        ///  <br/>  ],
        ///  <br/>   "count": 1
        ///  <br/>    }
        /// </param>
        /// <returns></returns>
        [HttpPost]
        public object GetMilieuPunishStatistics(JObject json)
        {
            return statisticsDal.GetMilieuPunishStatistics(json);
        }

        /// <summary>
        /// 获取处室得分和目标分
        /// </summary>
        /// <param name="json">
        ///  请求参数：{startTime：开始时间，endTime：结束时间,}
        ///  <br/>
        ///  <br/>  返回参数:[
        ///  <br/> {
        ///  <br/>    "officeId":"026ff463-6aa2-9586-e82b-e62ea4f27b91",//处室id
        ///  <br/>  "officeName":"业务指导处",//处室名称
        ///  <br/>   "officeLeader":"4e446620-f9c6-a0bf-a92b-abe5f38d194d",//处室责任人id
        ///  <br/>  "userInfo":[
        ///  <br/>       {
        ///  <br/>          "userName":"费良汉",//用户名称
        ///  <br/>        "userId":"82869e39-58fa-19bb-3530-d4aeb2bda7e8",//用户id
        ///  <br/>           "targetScore":0,//目标分
        ///  <br/>          "score":5//得分
        ///  <br/>  }
        ///  <br/>    ]
        ///  <br/>    }
        ///  <br/>]
        /// </param>
        /// <returns></returns>
        [HttpPost]
        public object GetUserIntuitiveMap(JObject json) 
        {
            return statisticsDal.GetUserIntuitiveMap(json);
        }

        /// <summary>
        /// 获取处室得分和目标分
        /// </summary>
        /// <param name="json">
        ///  请求参数：{startTime：开始时间，endTime：结束时间,}
        ///  <br/>
        ///  <br/>  返回参数: [//处室列表
        ///  <br/> {
        ///  <br/>  "officeId": "0b3c1245-c32f-029a-d604-3cabfd86e235",//处室id
        ///  <br/>  "officeName": "投诉调查处",//处室名称
        ///  <br/>  "targetScore": 400,//目标分
        ///  <br/>   "score": 60//处室得分
        ///  <br/>  },
        ///  <br/>{
        ///  <br/>    "officeId": "fd916faa-20aa-787b-7910-43414f97a479",
        ///  <br/>   "officeName": "环境应急处",
        ///  <br/>   "targetScore": 400,
        ///  <br/>    "score": 60
        ///  <br/>    }
        ///  <br/>]
        /// </param>
        /// <returns></returns>
        [HttpPost]
        public object GetOfficeIntuitiveMap(JObject json)
        {
            return statisticsDal.GetOfficeIntuitiveMap(json);
        }

        /// <summary>
        /// 获取案件数量统计
        /// </summary>
        /// <param name="json">
        ///  请求参数：{type:赋分类型（0:特别赋分1: 典型案例,4直查案件）默认直查案件，startTime：开始时间，endTime：结束时间,}
        ///  <br/>
        ///  <br/>  返回参数:   [{
        ///  <br/> "officeId":"026ff463-6aa2-9586-e82b-e62ea4f27b91",//处室id
        ///  <br/>  "officeName":"业务指导处",//处室名称
        ///  <br/>    "officeLeader":"4e446620-f9c6-a0bf-a92b-abe5f38d194d",//处室领导id
        ///  <br/>     "officeCount":6,//处室总数
        ///  <br/>"userInfo":[//用户数组
        ///  <br/>    {
        ///  <br/>         "userName":"费良汉",//处室下用户名
        ///  <br/>          "userId":"82869e39-58fa-19bb-3530-d4aeb2bda7e8",//处室下用户id
        ///  <br/>        "userCount":1//用户案件数
        ///  <br/>   }
        ///  <br/>     ]
        ///  <br/>   }
        ///  <br/>]
        /// </param>
        /// <returns></returns>
        [HttpPost]
        public object GetCountIntuitiveMap(JObject json)
        {
            return statisticsDal.GetCountIntuitiveMap(json);
        }
 
    }
}
