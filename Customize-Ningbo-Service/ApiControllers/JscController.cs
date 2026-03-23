using Customize_Ningbo_Service.DAL;
using Customize_Ningbo_Service.Models.DataModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ustomize_Ningbo_Service.ApiControllers;

namespace Customize_Ningbo_Service.ApiControllers
{
    /// <summary>
    /// 驾驶舱相关接口
    /// </summary>
    public class JscController : ApiController
    {
        private readonly IWebHostEnvironment hostingEnvironment;
        private static string MidDB;
        private static IConfiguration configuration;

        JscDal JscDal;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="dbContext"></param>
        /// <param name="config"></param>
        public JscController(IWebHostEnvironment environment, NingBoServeContext dbContext, IConfiguration config)
        {
            hostingEnvironment = environment;
            JscDal = new JscDal(dbContext);
            configuration = config;
            MidDB = configuration.GetSection("MidDB")?.Value;//中间库名
        }


        /// <summary>
        /// 获取环境信访案件列表
        /// </summary>
        /// <param name="json">
        /// 输入参数：{sDate:开始时间(默认当年第一天),eDate:结束时间(默认当前时间)}<br/>
        /// 返回参数：{WaterCount：水数量, NoiseCount：声数量, GasCount：气数量, OtherCount：其他数量,total:总数,districtItems:[{district:地区,count:数量}] }
        /// </param>
        /// <returns>
        /// </returns>
        [HttpPost]
        public async Task<object> getHJXFAJList(JObject json)
        {
            dynamic js = json;
            var dtn = DateTime.Now;
            DateTime? sDate = js.sDate; if (!sDate.HasValue) { sDate = dtn.AddMonths(1 - dtn.Month).AddDays(1 - dtn.Day); }
            DateTime? eDate = js.eDate; if (!eDate.HasValue) { eDate = dtn; }

            return await JscDal.getHJXFAJList(sDate.Value, eDate.Value, MidDB);
        }


        /// <summary>
        /// 获取行政处罚列表
        /// </summary>
        /// <param name="json">
        /// 输入参数：{sDate:开始时间(默认当年第一天),eDate:结束时间(默认当前时间)}<br/>
        /// 返回参数：{total:案件数量总数, money:处罚金额, ARJFCount:按日计罚, XCTCCount:限产停产,districtItems:[{district:地区,count:数量,money:金额}]}
        /// </param>
        /// <returns>
        /// </returns>
        [HttpPost]
        public async Task<object> getXZCFList(JObject json)
        {
            dynamic js = json;
            var dtn = DateTime.Now;
            DateTime? sDate = js.sDate; if (!sDate.HasValue) { sDate = dtn.AddMonths(1 - dtn.Month).AddDays(1 - dtn.Day); }
            DateTime? eDate = js.eDate; if (!eDate.HasValue) { eDate = dtn; }

            return await JscDal.getXZCFList(sDate.Value, eDate.Value, MidDB);
        }

        /// <summary>
        /// 获取应急管理
        /// </summary>
        /// <param name="json">
        /// 输入参数：{sDate:开始时间(默认当年第一天),eDate:结束时间(默认当前时间)}<br/>
        /// 返回参数：{YJXYSJCount：应急响应事件, FXYXXCount：重点风险源家数, JCJLCount：检查家次, YJWZSum：物资数量，YHCount：隐患数量，ZGCount：整改数量，ZGRate：整改率 }
        /// </param>
        /// <returns>
        /// </returns>
        [HttpPost]
        public async Task<object> getYJGLList(JObject json)
        {
            dynamic js = json;
            var dtn = DateTime.Now;
            DateTime? sDate = js.sDate; if (!sDate.HasValue) { sDate = dtn.AddMonths(1 - dtn.Month).AddDays(1 - dtn.Day); }
            DateTime? eDate = js.eDate; if (!eDate.HasValue) { eDate = dtn; }

            return await JscDal.getYJGLList(sDate.Value, eDate.Value, MidDB);
        }
        /// <summary>
        /// 污染监控
        /// </summary>
        /// <param name="json">
        /// 输入参数：{sDate:开始时间(默认当年第一天),eDate:结束时间(默认当前时间)}<br/>
        /// 返回参数：{CD:传输有效率,CB:超标率,YDJKJS:用电监控家数,YDJKSSS:设施数, YDJKYCBJS:异常报警数,YDJKCZL:处置率}
        /// </param>
        /// <returns>
        /// </returns>
        [HttpPost]
        public async Task<object> getWRJKList(JObject json)
        {
            dynamic js = json;
            var dtn = DateTime.Now;
            DateTime? sDate = js.sDate; if (!sDate.HasValue) { sDate = dtn.AddMonths(1 - dtn.Month).AddDays(1 - dtn.Day); }
            DateTime? eDate = js.eDate; if (!eDate.HasValue) { eDate = dtn; }

            return await JscDal.getWRJKList(sDate.Value, eDate.Value, MidDB);
        }

        [HttpPost]
        public async Task<object> getDistrict(JObject json)
        {
            var path = Directory.GetCurrentDirectory() + "/Config/district.json";
            var text = System.IO.File.ReadAllText(path, Encoding.UTF8);
            var type = JsonConvert.DeserializeObject<List<items>>(text);
            return type.ToDictionary(x => x.code, x => x.name); ;
        }

        public class items
        {
            public string code { get; set; }
            public string name { get; set; }
        }


    }


}
