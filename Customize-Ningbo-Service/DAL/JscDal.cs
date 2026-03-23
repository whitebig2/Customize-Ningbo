using Customize_Ningbo_Service.Models.DataModels;

using System;
using System.Linq;
using System.Threading.Tasks;
using Customize_Ningbo_Service.Models.Tool;
using Customize_Ningbo_SXT_Service_Module.Models;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Newtonsoft.Json;

namespace Customize_Ningbo_Service.DAL
{

    /// <summary>
    /// 宁波智管服驾驶舱处理类
    /// </summary>
    public class JscDal
    {
        private NingBoServeContext dbContext;
        /// <summary>
        /// </summary>
        /// 初始化数据库链接
        /// <param name="dbContext"></param>
        public JscDal(NingBoServeContext dbContext)
        {
            this.dbContext = dbContext;
        }


        /// <summary>
        /// 环境信访案件列表
        /// </summary>
        /// <param name="sDate"></param>
        /// <param name="eDate"></param>
        /// <param name="MidDB"></param>
        /// <returns></returns>
        public async Task<object> getHJXFAJList(DateTime sDate, DateTime eDate, string MidDB)
        {
            try
            {
                using (var db = new NingBoServeContext())
                {
                    var list = getDistrict();
                    var str = string.Format("select * from [{0}].[dbo].[YWSJ_HJXFAJJBXX] where [TSSJ]>='{1}' and [TSSJ]<='{2}'", MidDB, sDate.ToString("yyyy-MM-dd HH:mm:ss"), eDate.ToString("yyyy-MM-dd HH:mm:ss"));
                    var HJXF = SqlHelper.SqlQuery<YwsjHjxfajjbxx>(db, str).ToList();
                    var WaterCount = HJXF.Where(x => !string.IsNullOrEmpty(x.Wrlxzl) && x.Wrlxzl.Contains("水")).Count();
                    var NoiseCount = HJXF.Where(x => !string.IsNullOrEmpty(x.Wrlxzl) && x.Wrlxzl.Contains("声")).Count();
                    var GasCount = HJXF.Where(x => !string.IsNullOrEmpty(x.Wrlxzl) && x.Wrlxzl.Contains("气")).Count();
                    var districtCount = HJXF.OrderBy(x => x.Ssqx).GroupBy(x => x.Ssqx)
                        .Select(x => new
                        {
                            district = x.Key,
                            count = x.Count()
                        });
                    var districtItems = (from l in list
                                         join d in districtCount on l.code equals d.district into ld
                                         from ldi in ld.DefaultIfEmpty()
                                         select new
                                         {
                                             district = l.name,
                                             count = ldi != null ? ldi.count : 0
                                         }).ToList();
                    return new
                    {
                        WaterCount,
                        NoiseCount,
                        GasCount,
                        OtherCount = HJXF.Count - WaterCount - NoiseCount - GasCount,
                        total = HJXF.Count,
                        districtItems
                    };
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }



        /// <summary>
        /// 行政处罚列表
        /// </summary>
        /// <param name="sDate"></param>
        /// <param name="eDate"></param>
        /// <param name="MidDB"></param>
        /// <returns></returns>
        public async Task<object> getXZCFList(DateTime sDate, DateTime eDate, string MidDB)
        {
            try
            {
                using (var db = new NingBoServeContext())
                {
                    var list = getDistrict();
                    var str = string.Format("select * from [{0}].[dbo].[XZCF_JBXX] where [TBSJ]>='{1}' and [TBSJ]<='{2}'", MidDB, sDate.ToString("yyyy-MM-dd HH:mm:ss"), eDate.ToString("yyyy-MM-dd HH:mm:ss"));
                    var XZCF = SqlHelper.SqlQuery<XzcfJbxx>(db, str).ToList();
                    var ARJFCount = XZCF.Where(x => !string.IsNullOrEmpty(x.Cfzl) && x.Cfzl.Contains("罚款")).Count();//按日计罚
                    var XCTCCount = XZCF.Where(x => !string.IsNullOrEmpty(x.Cfzl) && x.Cfzl.Contains("停产")).Count();//限产停产
                    var total = XZCF.Count;
                    var money = XZCF.Sum(x => x.Fkse);
                    var districtCount = XZCF.OrderBy(x => x.Ssqx).GroupBy(x => x.Ssqx)
                        .Select(x => new
                        {
                            district = x.Key,
                            count = x.Count(),
                            money = x.Sum(y => y.Fkse)
                        });
                    var districtItems = (from l in list
                                         join d in districtCount on l.code equals d.district into ld
                                         from ldi in ld.DefaultIfEmpty()
                                         select new
                                         {
                                             district = l.name,
                                             count = ldi != null ? ldi.count : 0,
                                             money = ldi != null ? ldi.money : 0
                                         }).ToList();
                    return new
                    {
                        total,
                        money,
                        ARJFCount,
                        XCTCCount,
                        districtItems
                    };
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        /// <summary>
        /// 应急管理
        /// </summary>
        /// <param name="sDate"></param>
        /// <param name="eDate"></param>
        /// <param name="MidDB"></param>
        /// <returns></returns>
        public async Task<object> getYJGLList(DateTime sDate, DateTime eDate, string MidDB)
        {
            System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();
            try
            {
                using (var db = new NingBoServeContext())
                {
                    var list = getDistrict();
                    //应急事件
                    var str = string.Format("select * from [{0}].[dbo].[HJYJ_HJSJ] where [FSSJ]>='{1}' and [FSSJ]<='{2}'", MidDB, sDate.ToString("yyyy-MM-dd HH:mm:ss"), eDate.ToString("yyyy-MM-dd HH:mm:ss"));
                    var YJXYSJ= SqlHelper.SqlQuery<HjyjHjsj>(db, str).ToList();
                    var YJXYSJCount = YJXYSJ.Count();
                    //隐患排查
                    str = string.Format("select * from [{0}].[dbo].[HJYJ_FXYXX] where ZDJGQY='1'", MidDB);
                    var FXYXX = SqlHelper.SqlQuery<HjyjFxyxx>(db, str).ToList();
                    var FXYXXCount = FXYXX.Count();
                    
                    sw.Start();
                    str = string.Format("select * from [{0}].[dbo].[HJYJ_HJAQYHPC_JCJL] where [JCSJ]>='{1}' and [JCSJ]<='{2}'", MidDB, sDate, eDate);
                    var JCJL = SqlHelper.SqlQuery<HjyjHjaqyhpcJcjl>(db, str).ToList();
                    var JCJLCount = JCJL.Count();
                   
                    sw.Stop();
                    //应急准备
                    str = string.Format("select Xysl as Sum from [{0}].[dbo].[HJYJ_FXYYJWZ] ", MidDB, sDate.ToString("yyyy-MM-dd HH:mm:ss"), eDate.ToString("yyyy-MM-dd HH:mm:ss"));
                    var YJWZ = SqlHelper.SqlQuery<SumLei>(db, str).ToList();
                    var YJWZSum = YJWZ.Sum(x => x.Sum);
                    ////隐患整改率
                    str = string.Format("select * from [{0}].[dbo].[HJYJ_HJAQYHPC_ZGQK] ", MidDB);
                    var YH = SqlHelper.SqlQuery<HjyjHjaqyhpcZgqk>(db, str).ToList();
                    var YHCount = YH.Count();
                    var ZGCount = YH.Where(x => x.Zgzt == "整改完成").ToList().Count();
                    var ZGRate = 0M;
                    if (ZGCount != 0)
                    {
                        ZGRate = decimal.Parse(((decimal)ZGCount / (decimal)YHCount).ToString("f2")) * 100;
                    }

                    var YJXYSJdistrictCount = YJXYSJ.OrderBy(x => x.Ssqx).GroupBy(x => x.Ssqx)
                       .Select(x => new
                       {
                           district = x.Key,
                           count = x.Count()
                       });
                    var YJXYSJdistrictItems = (from l in list
                                         join d in YJXYSJdistrictCount on l.code equals d.district into ld
                                         from ldi in ld.DefaultIfEmpty()
                                         select new
                                         {
                                             district = l.name,
                                             count = ldi != null ? ldi.count : 0
                                         }).ToList();
                    //重点风险源家数
                    var FXYXXdistrictCount = FXYXX.OrderBy(x => x.Ssqx).GroupBy(x => x.Ssqx)
                     .Select(x => new
                     {
                         district = x.Key,
                         count = x.Count()
                     });
                    var FXYXXdistrictItems = (from l in list
                                               join d in FXYXXdistrictCount on l.code equals d.district into ld
                                               from ldi in ld.DefaultIfEmpty()
                                               select new
                                               {
                                                   district = l.name,
                                                   count = ldi != null ? ldi.count : 0
                                               }).ToList();
                    //检查家次
                    var JCJLdistrictCount = JCJL.OrderBy(x => x.Ssqx).GroupBy(x => x.Ssqx)
                     .Select(x => new
                     {
                         district = x.Key,
                         count = x.Count()
                     });
                    var JCJLdistrictItems = (from l in list
                                                  join d in JCJLdistrictCount on l.code equals d.district into ld
                                                  from ldi in ld.DefaultIfEmpty()
                                                  select new
                                                  {
                                                      district = l.name,
                                                      count = ldi != null ? ldi.count : 0
                                                  }).ToList();
                   
                    return new
                    {
                        YJXYSJCount,//应急响应事件
                        FXYXXCount,//重点风险源家数
                        JCJLCount,//检查家次
                        YJWZSum,//物资数量
                        YHCount,//隐患数量
                        ZGCount,//整改数量
                        ZGRate, //整改率
                        YJXYSJdistrictItems,//应急事件扩散区县
                        FXYXXdistrictItems,//重点风险源家数扩散到区县
                        JCJLdistrictItems,//检查家次扩散到区县
                    };
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }


        /// <summary>
        /// 污染监控
        /// </summary>
        /// <param name="sDate"></param>
        /// <param name="eDate"></param>
        /// <param name="MidDB"></param>
        /// <returns></returns>
        public async Task<object> getWRJKList(DateTime sDate, DateTime eDate, string MidDB)
        {
            try
            {
                using (var db = new NingBoServeContext())
                {
                    var FQstr = string.Format("select * from [{0}].[dbo].[WRYZXJC_FQPFKYXQK] where [KSSJ]>='{1}' and [JSSJ]<='{2}'", MidDB, sDate.ToString("yyyy-MM-dd HH:mm:ss"), eDate.ToString("yyyy-MM-dd HH:mm:ss"));
                    var FQWRJK = SqlHelper.SqlQuery<WryzxjcFqpfkyxqk>(db, FQstr).ToList();
                    var FSstr = string.Format("select * from [{0}].[dbo].[WRYZXJC_FSPFKYXQK] where [KSSJ]>='{1}' and [JSSJ]<='{2}'", MidDB, sDate.ToString("yyyy-MM-dd HH:mm:ss"), eDate.ToString("yyyy-MM-dd HH:mm:ss"));
                    var FSWRJK = SqlHelper.SqlQuery<WryzxjcFspfkyxqk>(db, FSstr).ToList();

                    var CS = (FQWRJK.Sum(x => decimal.Parse(x.Yxl)) + FSWRJK.Sum(x => decimal.Parse(x.Yxl))) / ((FQWRJK.Count - 1) + (FSWRJK.Count - 1));//有效率
                    var CB = (FQWRJK.Sum(x => decimal.Parse(x.Cbl)) + FSWRJK.Sum(x => decimal.Parse(x.Cbl))) / ((FQWRJK.Count - 1) + (FSWRJK.Count - 1));//超标率
                    var FQDWSstr = string.Format("select count(1) as Count from [{0}].[dbo].[WRYZXJC_FQPFK] ", MidDB);
                    var FQDWS = SqlHelper.SqlQuery<CountLei>(db, FQDWSstr).FirstOrDefault().Count;
                    var FSDWSstr = string.Format("select count(1) as Count from [{0}].[dbo].[WRYZXJC_FSPFK] ", MidDB);
                    var FSDWS = SqlHelper.SqlQuery<CountLei>(db, FSDWSstr).FirstOrDefault().Count;
                    var YDJKstr = string.Format("select * from [{0}].[dbo].[YDJK_QYSBGJ] where  [totalTime]>='{1}' and [totalTime]<='{2}'", MidDB, sDate.ToString("yyyy-MM-dd HH:mm:ss"), eDate.ToString("yyyy-MM-dd HH:mm:ss"));                  
                    var YDJKALL = SqlHelper.SqlQuery<YdjkQysbgj>(db, YDJKstr).ToList();
                    var TOTALTIME = YDJKALL.OrderByDescending(x => x.totalTime).Select(x => x.totalTime).FirstOrDefault();
                    var YDJK = YDJKALL.Where(x => x.totalTime.Value == DateTime.Parse(TOTALTIME.Value.ToString("yyyy-MM-dd"))).ToList();
                    var YDJKJS = YDJK.Sum(x => x.companyNum);
                    var YDJKSSS = YDJK.Sum(x => x.equipNum);
                    var YDJKYCBJS = YDJKALL.Sum(x => x.warnNum);
                    var YDJKCZL = YDJK.Sum(x => x.punishNum) / YDJK.Sum(x => x.warnNum)*100;
                    //var YDJKCZL =decimal.Parse((YDJK.Where(x => x.warnDealRate != null).Sum(x => decimal.Parse(x.warnDealRate.Replace("%", "")))/ YDJK.Where(x => x.warnDealRate != null).Count()).ToString("f1"));
                    var VOCDWS = 0;
                    var ZDWRYJS = 0;
                    return new
                    {
                        CS,
                        CB,
                        FQDWS,//废气点位数
                        FSDWS,//废水点位数
                        VOCDWS, //VOC点位数
                        ZDWRYJS,
                        YDJKJS,//用电监控家数
                        YDJKSSS,//设施数
                        YDJKYCBJS,//异常报警数
                        YDJKCZL //处置率
                    };
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }


        public List<items> getDistrict()
        {
            var path = Directory.GetCurrentDirectory() + "/Config/district.json";
            var text = File.ReadAllText(path, Encoding.UTF8);
            var type = JsonConvert.DeserializeObject<List<items>>(text);
            return type;
        }

        public class CountLei
        {
            public int Count { get; set; }
        }
        public class SumLei
        {
            public int? Sum { get; set; }
        }

        public class items
        {
            public string code { get; set; }
            public string name { get; set; }
        }


    }
}
