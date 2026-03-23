using Customize_Ningbo_Service.Models.DataModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Spire.Xls;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Data.SqlClient;
using Microsoft.AspNetCore.Hosting;
using ustomize_Ningbo_Service.ApiControllers;
using Newtonsoft.Json.Linq;
using System.Globalization;

namespace Customize_Ningbo_Service.ApiControllers
{
    /// <summary>
    /// 
    /// </summary>
    //[Route("api/[controller]/[action]")]
    //[ApiController]
    public class ExcleToolController : ApiController
    {
        private readonly IWebHostEnvironment hostingEnvironment;
        DAL.LawEnforcementDal lawEnforcementDal;
        DAL.AreaInfoDal areaInfoDal;
        DAL.MilieuPunishDal milieuPunishDal;
        DAL.ActionProblemDal actionProblemDal;
        DAL.ProblemScoreDal problemScoreDal;
        DAL.PositiveListDal positiveListDal;
        DAL.PlusminusGradeDal plusminusGradeDal;
        DAL.SatisfactionDal satisfactionDal;
        DAL.TheExposureDal theExposureDal;
        DAL.PetitionDal petitionDal;
        DAL.EnvSafetyDal envSafetyDal;
        DAL.CaseEntryDal caseEntryDal;
        DAL.EvaluateDal evaluateDal;
        DAL.AutoMonNumDal autoMonNumDal;
        DAL.SpecialProblemDal specialProblemDal;

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="dbContext"></param>
        public ExcleToolController(IWebHostEnvironment environment, NingBoServeContext dbContext)
        {
            hostingEnvironment = environment;
            areaInfoDal = new DAL.AreaInfoDal(dbContext);
            lawEnforcementDal = new DAL.LawEnforcementDal(dbContext);
            milieuPunishDal = new DAL.MilieuPunishDal(dbContext);
            actionProblemDal = new DAL.ActionProblemDal(dbContext);
            problemScoreDal = new DAL.ProblemScoreDal(dbContext);
            positiveListDal = new DAL.PositiveListDal(dbContext);
            plusminusGradeDal = new DAL.PlusminusGradeDal(dbContext);
            satisfactionDal = new DAL.SatisfactionDal(dbContext);
            theExposureDal = new DAL.TheExposureDal(dbContext);
            petitionDal = new DAL.PetitionDal(dbContext);
            envSafetyDal = new DAL.EnvSafetyDal(dbContext);
            caseEntryDal = new DAL.CaseEntryDal(dbContext);
            evaluateDal = new DAL.EvaluateDal(dbContext);
            autoMonNumDal = new DAL.AutoMonNumDal(dbContext);
            specialProblemDal = new DAL.SpecialProblemDal(dbContext);

            try
            {
                var path = basePath + "\\Config\\TempExcelsType.json";
                if (System.IO.File.Exists(path))
                {
                    var contents = System.IO.File.ReadAllText(path);
                    var items = JsonConvert.DeserializeObject<List<ExcleType>>(contents).ToList();
                    foreach (var r in items)
                    {
                        if (ETemps.ContainsKey(r.Code))
                        {
                            ETemps[r.Code] = r;
                        }
                        else ETemps.Add(r.Code, r);
                    }
                }
            }
            catch { }
        }

        /// <summary>
        /// 模板文件定义
        /// </summary>
        public static Dictionary<string, ExcleType> ETemps = new Dictionary<string, ExcleType>();
        /// <summary>
        /// 当前程序所在文件夹
        /// </summary>
        public static string basePath = Directory.GetCurrentDirectory();



        ///// <summary>
        ///// 加载初始化
        ///// </summary>
        //public ExcleToolController()
        //{

        //}

        /// <summary>
        /// 获取导入模板列表
        /// </summary>
        /// <param name="subtype">
        /// 输入参数:{subtype:#业务类型(可以为空)}
        /// 返回参数:[{tempname:模板名称,subtype:业务类型,code:业务编号,url:文件相对路径,sort:排序}]或者返回:EER:+错误提示
        /// </param>
        /// <returns></returns>
        [HttpGet]
        [AllowAnonymous]
        public async Task<object> GetTempFils(int? subtype)
        {
            try
            {
                var path = basePath + "\\Config\\TempExcels.json";
                if (!System.IO.File.Exists(path))
                {
                    return "EER:未配置模板内容";
                }
                var contents = await System.IO.File.ReadAllTextAsync(path);
                var items = JsonConvert.DeserializeObject<List<DowloadExcel>>(contents);
                if (subtype.HasValue)
                    return items.Where(t => t.subtype == subtype).OrderBy(t => t.sort).ToList();
                else return items.OrderBy(t => t.sort).ToList();
            }
            catch (Exception ex)
            {
                return "EER:" + ex.Message;
            }
        }

        /// <summary>
        /// 上传EXCLE导入文件
        /// </summary>
        /// <param name="pt">
        /// 输入参数:{files:#单文件,subtype:#站点类型,dtype:#数据类型,userid:#用户ID,user:#用户姓名,remark:备注可为空}<br/>
        /// 返回参数;{msg;消息提示, state:true/false, url;文件相对路径}
        /// </param>
        /// <returns></returns>
        [HttpPost]
        public async Task<object> UploadExcelDoc([FromForm] UploadExcle pt)
        {
            try
            {
                using (var db = new NingBoServeContext())
                {
                    string path = "/UpFiles/Excle/";
                    string uploadFolderPath = basePath + path;
                    string url = "";
                    var formFile = pt.files;//单文件上传

                    Guid id = Guid.NewGuid();
                    string name = formFile.FileName;
                    string extension = Path.GetExtension(formFile.FileName).ToLower();
                    string newFileName = id.ToString().Replace("-", "") + extension;

                    if (!Directory.Exists(uploadFolderPath))//如果不存在就创建file文件夹
                    {
                        Directory.CreateDirectory(uploadFolderPath);
                    }
                    string fpath = Path.Combine(uploadFolderPath, newFileName);
                    string newFileUrl = path + newFileName;//相对路径
                    url = newFileUrl;
                    if (formFile.Length == 0)
                    {
                        return new { msg = "EER:文件为空文件!", state = false, url = "" };
                    }

                    if (extension.Equals(".xls"))//由于该控件只支持xlsx格式
                    {
                        fpath = fpath + "x";
                        Workbook workbook = new Workbook();
                        workbook.LoadFromStream(formFile.OpenReadStream());
                        //保存为xlsx格式
                        workbook.SaveToFile(fpath);
                    }
                    else
                    {
                        using (var stream = new FileStream(fpath, FileMode.Create))
                        {
                            await formFile.CopyToAsync(stream);
                        }
                    }

                    string Headinf = "";//表头信息对比
                    string msginf = "";//导入数据校对
                    //改造的话，需要增加标题列字典，第一版不考虑
                    //读取EXCLE
                    using (ExcelPackage package = new ExcelPackage(new FileInfo(fpath)))
                    {
                        try
                        {
                            var st = package.Workbook.Worksheets.Select(t => t.Name).ToArray();
                            var worksheet = package.Workbook.Worksheets[st[0]];
                            if (worksheet == null)
                            {
                                return new { msg = "EER:不存在Sheet1表", state = false, url = newFileUrl };
                            }

                            //校验header，读取默认配置
                            var ue = pt;
                            if (string.IsNullOrWhiteSpace(pt.code) || !ETemps.ContainsKey(pt.code))
                                return new { msg = $"EER:导入模板《{pt.tempname}》不存在或未配置相关信息", state = false, url = newFileUrl };

                            var einfo = ETemps[pt.code];//模板配置

                            //标题所在行
                            var start = einfo.TRowStart;

                            //if (einfo.Titles.Count()!=(einfo.TColEnd-einfo.TColStart+1)) //中断比较
                            //{ return new { msg = $"EER:导入模板《{pt.tempname}》的表头开始与结束列与表头不匹配", state = false }; }

                            //校验表头
                            var qtdic = einfo.Titles.ToDictionary(t => t);
                            for (int i = einfo.TColStart; i <= einfo.TColEnd; i++)
                            {
                                string title = worksheet.Cells[start, i].Text.Trim();
                                if (!qtdic.ContainsKey(title))
                                {
                                    worksheet.Cells[start, i].AddComment("表头不正确:" + title, "校验");
                                    worksheet.Cells[start, i].Style.Font.Color.SetColor(System.Drawing.Color.Red);
                                    Headinf += "第" + i + "列,";
                                }
                            }
                            //是否一次告诉所有问题
                            //if (!string.IsNullOrEmpty(Headinf)) 
                            //{ return new { msg = $"EER:导入模板《{pt.tempname}》的{Headinf}与设定的表头不一致; ", state = false }; }


                            //开始数据校验并处理保存
                            var end = worksheet.Dimension.End;


                            //object[,] eitems = new object[end.Row - einfo.VRowStart + 1, einfo.VColEnd - einfo.VColStart + 1];
                            //用字典代替二元数组,用object的好处在于预留后期类型判断
                            List<Dictionary<string, object>> dataList = new List<Dictionary<string, object>>();

                            var vtdic = einfo.CheckVal.ToDictionary(t => t);

                            for (int r = einfo.VRowStart; r <= end.Row; r++)//数据开始行
                            {
                                //对数据数组，行开始需要把头部行数提出
                                var dataR = r - einfo.VRowStart;
                                //如每行有编号，需要校验该行是否已经导入
                                // do
                                //string rwid = worksheet.Cells[r, einfo.VTimeCol].Text;
                                //if (string.IsNullOrEmpty(rwid)) continue;//该行为空数据

                                //校验时间格式是否正确
                                string trw = worksheet.Cells[r, einfo.VTimeCol].Text;
                                
                                if (string.IsNullOrEmpty(trw)) continue;//该行为空数据
                                //DateTime dt2;
                                //if (!DateTime.TryParse(trw, out dt2))
                                //{
                                //    msginf += "第" + r + "行第" + einfo.VTimeCol + "列时间不正确;";
                                //}
                                Dictionary<string, object> data = new Dictionary<string, object>();
                                // if (!locas.ContainsKey(rw1))//编号匹配或该行Id匹配
                                //{
                                //开始校验该数据
                                for (int c = einfo.VColStart; c <= einfo.VColEnd; c++)
                                {
                                    // 数据列标题
                                    string title = worksheet.Cells[start, c].Text.Trim();

                                    //因为数据量位置和表格位置不一样，需要单独提出来
                                    //var dataC = c - einfo.VColStart;
                                    //当存在时，则不再进行添加
                                    if (!data.ContainsKey(title))
                                    {
                                        data.Add(title, worksheet.Cells[r, c].Text);
                                    }
                                    else
                                    {
                                        package.Workbook.Worksheets[st[0]].Cells[start, c].AddComment("该数据列存在重复", "校验");
                                        package.Workbook.Worksheets[st[0]].Cells[r, c].Style.Font.Color.SetColor(System.Drawing.Color.Red);
                                    }

                                    #region 未调整前
                                    //if (einfo.VTimeCol == c)
                                    //{
                                    //    eitems[dataR, dataC] = worksheet.Cells[r, einfo.VTimeCol].Text;
                                    //}
                                    //else
                                    //{
                                    //    //data.Add(title, worksheet.Cells[r, c].Text);
                                    //    eitems[dataR, dataC] = worksheet.Cells[r, c].Value;
                                    //}
                                    //需要校验的列
                                    //string title = worksheet.Cells[start, c].Text.Trim();
                                    //if (vtdic.ContainsKey(title))
                                    //{
                                    //    if (string.IsNullOrWhiteSpace(eitems[dataR, dataC].ToString()))
                                    //    {
                                    //        package.Workbook.Worksheets[st[0]].Cells[r, c].AddComment("该数据为空或不正确", "校验");
                                    //        package.Workbook.Worksheets[st[0]].Cells[r, c].Style.Font.Color.SetColor(System.Drawing.Color.Red);
                                    //    }
                                    //}
                                    #endregion
                                    //需要校验的列
                                    //string title = worksheet.Cells[start, c].Text.Trim();
                                    if (vtdic.ContainsKey(title))
                                    {
                                        if (string.IsNullOrWhiteSpace(data[title].ToString()))
                                        {
                                            package.Workbook.Worksheets[st[0]].Cells[r, c].AddComment("该数据为空或不正确", "校验");
                                            package.Workbook.Worksheets[st[0]].Cells[r, c].Style.Font.Color.SetColor(System.Drawing.Color.Red);
                                        }
                                    }

                                }

                                dataList.Add(data);
                                // }
                                //else
                                //{
                                //    package.Workbook.Worksheets[st[0]].Cells[r, scode].AddComment("该记录已经导入", "校验");
                                //    package.Workbook.Worksheets[st[0]].Cells[r, scode].Style.Font.Color.SetColor(System.Drawing.Color.Red);
                                //    Headinf += "第" + r + "行,";
                                //}
                            }
                            //数据存储，可以考虑单独接入录入功能，同时校验数据
                            //新数据存储einfo
                            object msg;
                            switch (einfo.Code)
                            {
                                case "No01":
                                    msg = await AddOrUpdLawEnforcement(dataList, einfo.Titles, pt);
                                    if (msg.ToString() != "ok")
                                    {
                                        return new { msg = "导入数据异常！", state = false, url = url, info = msg };
                                    }
                                    break;
                                case "No02":
                                    msg = await AddOrUpdMilieuPunish(dataList, einfo.Titles, pt);
                                    if (msg.ToString() != "ok")
                                    {
                                        return new { msg = "导入数据异常！", state = false, url = url, info = msg };
                                    }
                                    break;
                                case "No03":
                                    msg = await AddOrUpdActionProblem(dataList, einfo.Titles, pt);
                                    if (msg.ToString() != "ok")
                                    {
                                        return new { msg = "导入数据异常！", state = false, url = url, info = msg };
                                    }
                                    break;
                                case "No04":
                                     msg = await AddOrUpdPositiveList(dataList, einfo.Titles, pt);
                                    if (msg.ToString() != "ok")
                                    {
                                        return new { msg = "导入数据异常！", state = false, url = url, info = msg };
                                    }
                                    break;
                                case "No05":
                                    msg = await AddOrUpdateSatisfaction(dataList, einfo.Titles, pt);
                                    if (msg.ToString() != "ok")
                                    {
                                        return new { msg = "导入数据异常！", state = false, url = url, info = msg };
                                    }
                                    break;
                                case "No06":
                                    msg = await AddOrUpdatePlusminusGrade(dataList, einfo.Titles, pt);
                                    if (msg.ToString() != "ok")
                                    {
                                        return new { msg = "导入数据异常！", state = false, url = url, info = msg };
                                    }
                                    break;
                                case "No07":
                                    msg = await AddOrUpdateTheExposure(dataList, einfo.Titles, pt);
                                    if (msg.ToString() != "ok")
                                    {
                                        return new { msg = "导入数据异常！", state = false, url = url, info = msg };
                                    }
                                    break;
                                case "No08":
                                    msg = await AddOrUpdPetition(dataList, einfo.Titles, pt);
                                    if (msg.ToString() != "ok")
                                    {
                                        return new { msg = "导入数据异常！", state = false, url = url, info = msg };
                                    }
                                    break;
                                case "No09":
                                    msg = await AddOrUpdCaseEntry(dataList, einfo.Titles, pt);
                                    if (msg.ToString() != "ok")
                                    {
                                        return new { msg = "导入数据异常！", state = false, url = url, info = msg };
                                    }
                                    break;
                                case "No10":
                                    msg = await AddOrUpdateEnvSafety(dataList, einfo.Titles, pt);
                                    if (msg.ToString() != "ok")
                                    {
                                        return new { msg = "导入数据异常！", state = false, url = url, info = msg };
                                    }
                                    break;
                                case "No11":
                                    msg = await AddOrUpdateAutoMonNum(dataList, einfo.Titles, pt);
                                    if (msg.ToString() != "ok")
                                    {
                                        return new { msg = "导入数据异常！", state = false, url = url, info = msg };
                                    }
                                    break;
                                case "No12":
                                    msg = await AddOrUpdEvaluate(dataList, einfo.Titles, pt);
                                    if (msg.ToString() != "ok")
                                    {
                                        return new { msg = "导入数据异常！", state = false, url = url, info = msg };
                                    }
                                    break;
                                case "No13":
                                    msg = await AddOrUpdateSpecialProblem(dataList, einfo.Titles, pt);
                                    if (msg.ToString() != "ok")
                                    {
                                        return new { msg = "导入数据异常！", state = false, url = url, info = msg };
                                    }
                                    break;
                                default:
                                    break;
                            }
                        }
                        catch (Exception ex)
                        {
                            package.Save();
                            return new { msg = Headinf + msginf + ",EER:" + ex.ToString(), state = false, url = newFileUrl };
                        }
                        if (!string.IsNullOrEmpty(msginf))
                        {
                            msginf = $"《{pt.tempname}》的{msginf}输入数据为空或不符合规范;";
                        }
                        if (!string.IsNullOrEmpty(msginf) || !string.IsNullOrEmpty(Headinf))
                        {
                            package.Save();
                            return new { msg = Headinf + msginf, state = false, url = newFileUrl };
                        }
                        return new { msg = "导入成功！", state = true, url = url };
                    }
                }
            }
            catch (Exception ex)
            {
                return new { msg = "EER:" + ex.Message, state = false, url = "" };
            }
        }

        /// <summary>
        /// 每张导入表单独处理
        /// </summary>
        /// <param name="items">Excle导入的数据</param>
        /// <param name="code">模板编号</param>
        /// <returns></returns>
        private static async Task<string> DealExcle(object[,] items, string code)
        {
            try
            {
                using (var db = new NingBoServeContext())
                {
                    var q = await db.ActionLeaderss.FindAsync();

                    return "ok";
                }
            }
            catch (Exception ex)
            {
                return "EER:" + ex.Message;
            }
        }

        #region 数据入库接口
        /// <summary>
        /// 执法力度数据表导入处理
        /// </summary>
        /// <param name="dataList">数据列表</param>
        /// <param name="title">数据标题列表</param>
        /// <param name="pt">文件信息</param>
        /// <returns></returns>
        private async Task<string> AddOrUpdLawEnforcement(List<Dictionary<string, object>> dataList, List<string> title, UploadExcle pt)
        {
            try
            {
                using (var db = new NingBoServeContext())
                {
                    string errinfo = "";
                    //便利数据列表
                    foreach (var dic in dataList)
                    {
                        var updatemark = 0;//默认更新
                        if (pt.updatemark.HasValue)
                        {
                            updatemark = pt.updatemark.Value;
                        }
                        Dictionary<string, object> dicData = new Dictionary<string, object>();
                        //LawEnforcement i = new LawEnforcement();
                        var areaName = dic["区县"].ToString();
                        //目前临时性过滤，考虑最后行标题为空或者合计时
                        if (!string.IsNullOrEmpty(areaName) && areaName != "合计")
                        {
                            var time = DateTime.Parse(dic["时间（年月）"].ToString());
                            //当存在更新标记时，对数据进行更新，否则直接入库
                            if (updatemark == 1)
                            {
                                //每张表唯一字段限死，因为要确定唯一数量，如果数量出来不唯一，则不做更新
                                //每张表唯一都不一样，所以暂时不做该字段处理，先限死，就算传近年来也需要任务判断唯一
                                //因为目前存了区县历史名称，所以不考虑id查询
                                var dbinfo = db.LawEnforcements.Where(x => x.LawEnforcementTime == time && x.LawEnforcementAreaName == areaName).ToList();
                                if (dbinfo.Count() > 1)
                                {
                                    return "EER:"+areaName + "区域" + time.ToString("yyyy年MM月") + "存在多条数据，无法进行更新" + "/r/n";
                                }
                                else if (dbinfo.Count() == 1)
                                {
                                    //当只有一条记录时，同时，赋值记录id
                                    dicData.Add("rowState", "upd");
                                    dicData.Add("id", dbinfo.FirstOrDefault().LawEnforcementId);
                                }
                                else
                                {
                                    updatemark = 0;//当数据为空，标记改为新增
                                }
                            }

                            //根据标记，当数据入库不为更新时，增加新增标记和新id
                            if (updatemark != 1)
                            {
                                dicData.Add("rowState", "add");
                                dicData.Add("id", Guid.NewGuid());
                            }

                            dicData.Add("time", time);
                            dicData.Add("amount", dic["处罚金额（万）"]);//执法力度记录时间
                            dicData.Add("casesNum", dic["案件数"]);//案件数
                            dicData.Add("userName", pt.user);//用户
                            dicData.Add("userId", pt.userid);//用户id
                            var areaId = await areaInfoDal.GetAreaIdByName(areaName);
                            if (!areaId.HasValue)
                            {
                                errinfo += "在基础信息中找不到对应区域，区域名：" + areaName + "/r/n";
                            }
                            dicData.Add("areaId", areaId);//关联区域id
                            dicData.Add("areaName", areaName);//关联区域名称（录入时）
                            var jsonstr = JsonConvert.SerializeObject(dicData);
                            var json = JObject.Parse(jsonstr);
                            //处理数据，将数据转换成表数据，后期是不是可以考虑由配置文件来完成转换
                            var msg = await lawEnforcementDal.AddOrUpdateLawEnforcement(json);
                            if (msg is bool)
                            {
                                if (!(bool)msg)
                                {
                                    //当返回为ture或者fales时
                                    return "EER:" + msg;
                                }
                            }
                            else
                            {
                                return "EER:" + msg;
                            }
                        }
                    }
                    if (!string.IsNullOrEmpty(errinfo))
                    {
                        return "EER:部分数据导入成功," + errinfo;
                    }
                    else
                    {
                        return "ok";
                    }
                }
            }
            catch (Exception ex)
            {
                return "EER:" + ex.Message;
            }
        }

        private async Task<string> AddOrUpdMilieuPunish(List<Dictionary<string, object>> dataList, List<string> title, UploadExcle pt)
        {
            try
            {
                using (var db = new NingBoServeContext())
                {
                    string errinfo = "";
                    //便利数据列表
                    foreach (var dic in dataList)
                    {
                        var updatemark = 0;//默认更新
                        if (pt.updatemark.HasValue)
                        {
                            updatemark = pt.updatemark.Value;
                        }
                        Dictionary<string, object> dicData = new Dictionary<string, object>();
                        //LawEnforcement i = new LawEnforcement();
                        var areaName = dic["区县"].ToString();
                        //目前临时性过滤，考虑最后行标题为空或者合计时
                        if (!string.IsNullOrEmpty(areaName) && areaName != "合计")
                        {
                            var time = DateTime.Parse(dic["填报时间（年月）"].ToString());
                            var enterprise = dic["企业名称"].ToString();//
                            var caseType = getCaseType(dic["是否属于五类案件"].ToString());//

                            //当存在更新标记时，对数据进行更新，否则直接入库
                            if (updatemark == 1)
                            {
                                //每张表唯一字段限死，因为要确定唯一数量，如果数量出来不唯一，则不做更新
                                //每张表唯一都不一样，所以暂时不做该字段处理，先限死，就算传近年来也需要任务判断唯一
                                //因为目前存了区县历史名称，所以不考虑id查询
                                var dbinfo = db.MilieuPunishes.Where(x => x.MilieuPunishTime == time && x.MilieuPunishAreaName == areaName
                                && x.MilieuPunishEnterprise == enterprise && x.MilieuPunishCaseType == caseType).ToList();
                                if (dbinfo.Count() > 1)
                                {
                                    return "EER:"+areaName + "区域" + time.ToString("yyyy年MM月") + enterprise + "企业" + dic["是否属于五类案件"] + "类型案件存在多条数据，无法进行更新" + "/r/n";
                                }
                                else if (dbinfo.Count() == 1)
                                {
                                    //当只有一条记录时，同时，赋值记录id
                                    dicData.Add("rowState", "upd");
                                    dicData.Add("id", dbinfo.FirstOrDefault().MilieuPunishId);
                                }
                                else
                                {
                                    updatemark = 0;//当数据为空，标记改为新增
                                }
                            }

                            //根据标记，当数据入库不为更新时，增加新增标记和新id
                            if (updatemark != 1)
                            {
                                dicData.Add("rowState", "add");
                                dicData.Add("id", Guid.NewGuid());
                            }

                            dicData.Add("time", time);//填报时间（年月）
                            dicData.Add("enterprise", enterprise);//企业名称
                            dicData.Add("summary", dic["案由"]);//案由
                            dicData.Add("amount", dic["处罚金额（万）"]);//处罚金额
                            dicData.Add("caseType", caseType);//五类案件类（0：按日记罚，1：查封扣押，2：停产停线，3：行政拘留，4环境犯罪）
                            dicData.Add("userName", pt.user);//用户
                            dicData.Add("userId", pt.userid);//用户id

                            var areaId = await areaInfoDal.GetAreaIdByName(areaName);
                            if (!areaId.HasValue)
                            {
                                errinfo += "在基础信息中找不到对应区域，区域名：" + areaName + "/r/n";
                            }
                            dicData.Add("areaId", areaId);//关联区域id
                            dicData.Add("areaName", areaName);//关联区域名称（录入时）
                            var jsonstr = JsonConvert.SerializeObject(dicData);
                            var json = JObject.Parse(jsonstr);
                            //处理数据，将数据转换成表数据，后期是不是可以考虑由配置文件来完成转换
                            var msg = await milieuPunishDal.AddOrUpdateMilieuPunish(json);
                            if (msg is bool)
                            {
                                if (!(bool)msg)
                                {
                                    //当返回为ture或者fales时
                                    return "EER:" + msg;
                                }
                            }
                            else
                            {
                                return "EER:" + msg;
                            }
                        }
                    }
                    if (!string.IsNullOrEmpty(errinfo))
                    {
                        return "EER:部分数据导入成功," + errinfo;
                    }
                    else
                    {
                        return "ok";
                    }
                }
            }
            catch (Exception ex)
            {
                return "EER:" + ex.Message;
            }
        }

        private async Task<string> AddOrUpdateSatisfaction(List<Dictionary<string, object>> dataList, List<string> title, UploadExcle pt)
        {
            try
            {
                using (var db = new NingBoServeContext())
                {
                    string errinfo = "";
                    //便利数据列表
                    foreach (var dic in dataList)
                    {
                        var updatemark = 0;//默认更新
                        if (pt.updatemark.HasValue)
                        {
                            updatemark = pt.updatemark.Value;
                        }
                        Dictionary<string, object> dicData = new Dictionary<string, object>();                        
                        var areaName = dic["区县"].ToString();                        
                        if (!string.IsNullOrEmpty(areaName))
                        {
                            var time = DateTime.Parse(dic["时间"].ToString()+"-1-1");
                            var score = decimal.Parse(dic["年度得分"].ToString());
                            var satisfaction = decimal.Parse(dic["满意度"].ToString());
                            var reason = dic["扣分原因"].ToString();

                            //当存在更新标记时，对数据进行更新，否则直接入库
                            if (updatemark == 1)
                            {
                                //每张表唯一字段限死，因为要确定唯一数量，如果数量出来不唯一，则不做更新
                                //每张表唯一都不一样，所以暂时不做该字段处理，先限死，就算传近年来也需要任务判断唯一
                                //因为目前存了区县历史名称，所以不考虑id查询
                                var dbinfo = db.Satisfactions.Where(x => x.SatisfactionDate == time && x.SatisfactionAreaName == areaName).ToList();
                                if (dbinfo.Count() > 1)
                                {
                                    return "EER:"+areaName + "区域" + time.ToString("yyyy年")  + "满意度统计存在多条数据，无法进行更新" + "/r/n";
                                }
                                else if (dbinfo.Count() == 1)
                                {
                                    //当只有一条记录时，同时，赋值记录id
                                    dicData.Add("rowState", "upd");
                                    dicData.Add("id", dbinfo.FirstOrDefault().SatisfactionId);
                                }
                                else
                                {
                                    updatemark = 0;//当数据为空，标记改为新增
                                }
                            }

                            //根据标记，当数据入库不为更新时，增加新增标记和新id
                            if (updatemark != 1)
                            {
                                dicData.Add("rowState", "add");
                                dicData.Add("id", Guid.NewGuid());
                            }

                            dicData.Add("time", time);//填报时间（年）
                            dicData.Add("score", score);//年度得分
                            dicData.Add("satisfaction", satisfaction);//满意度
                            dicData.Add("reason", reason);//扣分原因
                            dicData.Add("userName", pt.user);//用户
                            dicData.Add("userId", pt.userid);//用户id

                            var areaId = await areaInfoDal.GetAreaIdByName(areaName);
                            if (!areaId.HasValue)
                            {
                                errinfo += "在基础信息中找不到对应区域，区域名：" + areaName + "/r/n";
                            }
                            dicData.Add("areaId", areaId);//关联区域id
                            dicData.Add("areaName", areaName);//关联区域名称（录入时）
                            var jsonstr = JsonConvert.SerializeObject(dicData);
                            var json = JObject.Parse(jsonstr);
                            //处理数据，将数据转换成表数据，后期是不是可以考虑由配置文件来完成转换
                            var msg = await satisfactionDal.AddOrUpdateSatisfaction(json);
                            if (msg is bool)
                            {
                                if (!(bool)msg)
                                {
                                    //当返回为ture或者fales时
                                    return "EER:" + msg;
                                }
                            }
                            else
                            {
                                return "EER:" + msg;
                            }
                        }
                    }
                    if (!string.IsNullOrEmpty(errinfo)) {
                        return "EER:部分数据导入成功," + errinfo;
                    } else {
                        return "ok";
                    }
                }
            }
            catch (Exception ex)
            {
                return "EER:" + ex.Message;
            }
        }
     
        private async Task<string> AddOrUpdatePlusminusGrade(List<Dictionary<string, object>> dataList, List<string> title, UploadExcle pt)
        {
            try
            {
                using (var db = new NingBoServeContext())
                {
                    string errinfo = "";
                    //便利数据列表
                    foreach (var dic in dataList)
                    {
                        var updatemark = 0;//默认更新
                        if (pt.updatemark.HasValue)
                        {
                            updatemark = pt.updatemark.Value;
                        }
                        Dictionary<string, object> dicData = new Dictionary<string, object>();
                        var areaName = dic["区县"].ToString();
                        if (!string.IsNullOrEmpty(areaName))
                        {
                            var type= getPlusminusGradeType(dic["类别"].ToString());                         
                            var cause = dic["加减分事由"].ToString();
                            var startTime = DateTime.Parse(dic["开始时间"].ToString());
                            var endTime = DateTime.Parse(dic["结束时间"].ToString());
                            var isAdd = true;
                            if (dic["加减分"].ToString() == "减分") {
                                isAdd = false;
                            }
                            var score=decimal.Parse(dic["分值"].ToString());
                          

                            //当存在更新标记时，对数据进行更新，否则直接入库
                            if (updatemark == 1)
                            {
                                //每张表唯一字段限死，因为要确定唯一数量，如果数量出来不唯一，则不做更新
                                //每张表唯一都不一样，所以暂时不做该字段处理，先限死，就算传近年来也需要任务判断唯一
                                //因为目前存了区县历史名称，所以不考虑id查询
                                var dbinfo = db.PlusminusGrades.Where(x =>x.PlusminusGradeAreaName == areaName&&x.PlusminusGradeStartTime==startTime&&x.PlusminusGradeEndTime==endTime).ToList();
                                if (dbinfo.Count() > 1)
                                {
                                    return "EER:"+areaName + "区域" + startTime.ToString("yyyy-MM-dd")+"至"+endTime.ToString("yyyy-MM-dd") + "加减分存在多条数据，无法进行更新" + "/r/n";
                                }
                                else if (dbinfo.Count() == 1)
                                {
                                    //当只有一条记录时，同时，赋值记录id
                                    dicData.Add("rowState", "upd");
                                    dicData.Add("id", dbinfo.FirstOrDefault().PlusminusGradeId);
                                }
                                else
                                {
                                    updatemark = 0;//当数据为空，标记改为新增
                                }
                            }

                            //根据标记，当数据入库不为更新时，增加新增标记和新id
                            if (updatemark != 1)
                            {
                                dicData.Add("rowState", "add");
                                dicData.Add("id", Guid.NewGuid());
                            }

                            dicData.Add("type", type);//类别
                            dicData.Add("cause", cause);//加减分事由                           
                            dicData.Add("startTime", startTime);//开始时间
                            dicData.Add("endTime", endTime);//结束时间
                            dicData.Add("isAdd", isAdd);//加减分
                            dicData.Add("score", score);//分值
                            dicData.Add("userName", pt.user);//用户
                            dicData.Add("userId", pt.userid);//用户id
                            var areaId = await areaInfoDal.GetAreaIdByName(areaName);
                            if (!areaId.HasValue)
                            {
                                errinfo += "在基础信息中找不到对应区域，区域名：" + areaName + "/r/n";
                            }
                            dicData.Add("areaId", areaId);//关联区域id
                            dicData.Add("areaName", areaName);//关联区域名称（录入时）
                            var jsonstr = JsonConvert.SerializeObject(dicData);
                            var json = JObject.Parse(jsonstr);
                            //处理数据，将数据转换成表数据，后期是不是可以考虑由配置文件来完成转换
                            var msg = await plusminusGradeDal.AddOrUpdatePlusminusGrade(json);
                            if (msg is bool)
                            {
                                if (!(bool)msg)
                                {
                                    //当返回为ture或者fales时
                                    return "EER:" + msg;
                                }
                            }
                            else
                            {
                                return "EER:" + msg;
                            }
                        }
                    }
                    if (!string.IsNullOrEmpty(errinfo))
                    {
                        return "EER:部分数据导入成功," + errinfo;
                    }
                    else
                    {
                        return "ok";
                    }
                }
            }
            catch (Exception ex)
            {
                return "EER:" + ex.Message;
            }
        }
        
        private async Task<string> AddOrUpdateTheExposure(List<Dictionary<string, object>> dataList, List<string> title, UploadExcle pt)
        {
            try
            {
                using (var db = new NingBoServeContext())
                {
                    string errinfo = "";
                    //便利数据列表
                    foreach (var dic in dataList)
                    {
                        var updatemark = 0;//默认更新
                        if (pt.updatemark.HasValue)
                        {
                            updatemark = pt.updatemark.Value;
                        }
                        Dictionary<string, object> dicData = new Dictionary<string, object>();
                        var areaName = dic["区县"].ToString();
                        if (!string.IsNullOrEmpty(areaName))
                        {
                            var type = getTheExposureType(dic["类别"].ToString());
                            var time = DateTime.Parse(dic["时间"].ToString());
                            var eventName = dic["事件名称"].ToString();
                            var bak = dic["备注"].ToString();
                            var isFinish = true;
                            if (dic["完成整改并结案"].ToString() == "否") {
                                isFinish = false;
                            }
                            var isInitiative = true;
                            if (dic["主动曝光或提供线索"].ToString() == "否") {
                                isInitiative = false;
                            }




                            //当存在更新标记时，对数据进行更新，否则直接入库
                            if (updatemark == 1)
                            {
                                //每张表唯一字段限死，因为要确定唯一数量，如果数量出来不唯一，则不做更新
                                //每张表唯一都不一样，所以暂时不做该字段处理，先限死，就算传近年来也需要任务判断唯一
                                //因为目前存了区县历史名称，所以不考虑id查询
                                var dbinfo = db.TheExposures.Where(x => x.TheExposureAreaName == areaName &&x.TheExposureTime==time&&x.TheExposureEventName==eventName).ToList();
                                if (dbinfo.Count() > 1)
                                {
                                    return "EER:"+areaName + "区域" + time+eventName + ",曝光或挂牌督办问题数存在多条数据，无法进行更新" + "/r/n";
                                }
                                else if (dbinfo.Count() == 1)
                                {
                                    //当只有一条记录时，同时，赋值记录id
                                    dicData.Add("rowState", "upd");
                                    dicData.Add("id", dbinfo.FirstOrDefault().TheExposureId);
                                }
                                else
                                {
                                    updatemark = 0;//当数据为空，标记改为新增
                                }
                            }

                            //根据标记，当数据入库不为更新时，增加新增标记和新id
                            if (updatemark != 1)
                            {
                                dicData.Add("rowState", "add");
                                dicData.Add("id", Guid.NewGuid());
                            }

                            dicData.Add("type", type);//类别
                            dicData.Add("time", time);//时间                           
                            dicData.Add("eventName", eventName);//事件名称
                            dicData.Add("isFinish", isFinish);//是否完成
                            dicData.Add("isInitiative", isInitiative);//是否主动
                            dicData.Add("bak", bak);//备注
                            dicData.Add("userName", pt.user);//用户
                            dicData.Add("userId", pt.userid);//用户id
                            var areaId = await areaInfoDal.GetAreaIdByName(areaName);
                            if (!areaId.HasValue)
                            {
                                errinfo += "在基础信息中找不到对应区域，区域名：" + areaName + "/r/n";
                            }
                            dicData.Add("areaId", areaId);//关联区域id
                            dicData.Add("areaName", areaName);//关联区域名称（录入时）
                            var jsonstr = JsonConvert.SerializeObject(dicData);
                            var json = JObject.Parse(jsonstr);
                            //处理数据，将数据转换成表数据，后期是不是可以考虑由配置文件来完成转换
                            var msg = await theExposureDal.AddOrUpdateTheExposure(json);
                            if (msg is bool)
                            {
                                if (!(bool)msg)
                                {
                                    //当返回为ture或者fales时
                                    return "EER:" + msg;
                                }
                            }
                            else
                            {
                                return "EER:" + msg;
                            }
                        }
                    }
                    if (!string.IsNullOrEmpty(errinfo))
                    {
                        return "EER:部分数据导入成功," + errinfo;
                    }
                    else
                    {
                        return "ok";
                    }
                }
            }
            catch (Exception ex)
            {
                return "EER:" + ex.Message;
            }
        }
        
        private async Task<string> AddOrUpdActionProblem(List<Dictionary<string, object>> dataList, List<string> title, UploadExcle pt)
        {
            try
            {
                using (var db = new NingBoServeContext())
                {
                    string errinfo = "";
                    //便利数据列表
                    foreach (var dic in dataList)
                    {
                        var updatemark = 0;//默认更新
                        if (pt.updatemark.HasValue)
                        {
                            updatemark = pt.updatemark.Value;
                        }
                        Dictionary<string, object> dicData = new Dictionary<string, object>();
                        var groupTeamName = dic["组别"].ToString();
                        //目前临时性过滤，考虑最后行标题为空或者合计时
                        if (!string.IsNullOrEmpty(groupTeamName) && groupTeamName != "合计")
                        {
                            //先根据专项行动名称匹配专项行动id
                            //专项行动名称来自计划，
                            var specialActionName = dic["专项行动"].ToString();
                            var classPlanInfo = db.ActionClassPlans.Where(x => x.ActionClassPlanName == specialActionName).FirstOrDefault();
                            if (classPlanInfo == null)
                            {
                                return "EER:" + specialActionName + "找不到专项行动计划记录信息";
                            }
                            var specialActionInfo = db.SpecialActions.Where(x => x.SpecialActionActionClassPlanid == classPlanInfo.ActionClassPlanId).FirstOrDefault();
                            if (specialActionInfo == null)
                            {
                                return "EER:" + specialActionName + "找不到专项行动记录信息";
                            }
                            var startTime = DateTime.Parse(dic["检查开始时间"].ToString());
                            var endTime = DateTime.Parse(dic["检查结束时间"].ToString());
                            var enterprise = dic["检查企业(点)"].ToString();
                            var areaName = dic["区域"].ToString();
                            var groupInfo = db.ActionGroups.Where(x => x.ActionGroupYear == startTime.Year).FirstOrDefault();
                            var groupTeamInfo = db.ActionGroupTeams.Where(x => x.ActionGroupTeamName == groupTeamName && x.ActionGroupTeamGroup == groupInfo.ActionGroupId).FirstOrDefault();
                            if (groupTeamInfo==null)
                            {
                                return "EER:" + groupTeamName+"找不到对应分组记录信息";
                            }
                            //当存在更新标记时，对数据进行更新，否则直接入库
                            if (updatemark == 1)
                            {
                                //每张表唯一字段限死，因为要确定唯一数量，如果数量出来不唯一，则不做更新
                                //每张表唯一都不一样，所以暂时不做该字段处理，先限死，就算传近年来也需要任务判断唯一
                                //因为目前存了区县历史名称，所以不考虑id查询
                                var dbinfo = db.ActionProblems.Where(x =>
                                x.ActionProblemType == 2 && x.ActionProblemActionGroupTeamId == groupTeamInfo.ActionGroupTeamId
                                && x.ActionProblemStartTime == startTime && x.ActionProblemEndTime == endTime
                                && x.ActionProblemCheckEnterprise == enterprise && x.ActionProblemArea == areaName
                                && x.ActionProblemSpecialActionId == specialActionInfo.SpecialActionId
                                ).ToList();
                                if (dbinfo.Count() > 1)
                                {
                                    return "EER:"+areaName + "区域" + startTime.ToString("yyyy年MM月dd日") + "存在多条数据，无法进行更新" + "/r/n";
                                }
                                else if (dbinfo.Count() == 1)
                                {
                                    //当只有一条记录时，同时，赋值记录id
                                    dicData.Add("rowState", "upd");
                                    dicData.Add("id", dbinfo.FirstOrDefault().ActionProblemId);
                                }
                                else
                                {
                                    updatemark = 0;//当数据为空，标记改为新增
                                }
                            }

                            //根据标记，当数据入库不为更新时，增加新增标记和新id
                            if (updatemark != 1)
                            {
                                dicData.Add("rowState", "add");
                                dicData.Add("id", Guid.NewGuid());
                            }

                            dicData.Add("type", 2);//专项行动对应问题类型（2:环境问题）
                            dicData.Add("actionGroupTeamId", groupTeamInfo.ActionGroupTeamId);//专项行动分组id
                            dicData.Add("checkTime", startTime);//检查时间（时间）
                            dicData.Add("area", areaName);//区域（目前字符串，前端输入）
                            dicData.Add("checkEnterprise", enterprise);//检查企业
                            dicData.Add("suggestion", getSuggestion(dic["拟处理意见"].ToString()));//拟处理意见(0:移交立案、1移交整改、2:市局立案、3:移交进一步调查)
                            dicData.Add("describe", dic["问题描述"].ToString());//问题描述
                            dicData.Add("specialActionId", specialActionInfo.SpecialActionId);//专项行动id
                            dicData.Add("actionGroupTeamName", groupTeamName);//任务创建时，关联组别名称
                            dicData.Add("startTime", startTime);//开始时间
                            dicData.Add("endTime", endTime);//结束时间
                            var jsonstr = JsonConvert.SerializeObject(dicData);
                            var json = JObject.Parse(jsonstr);
                            //处理数据，将数据转换成表数据，后期是不是可以考虑由配置文件来完成转换
                            var msg = await actionProblemDal.AddOrUpdateActionProblem(json);
                            if (msg is bool)
                            {
                                if ((bool)msg)
                                {
                                    //主办
                                    //当主表数据生成成功时，录入子表
                                    //拼装子表数据

                                   
                                    var main = dic["主办"].ToString();
                                    if (!string.IsNullOrEmpty(main))
                                    {
                                        var real = string.IsNullOrEmpty(dic["赋分(主办)"].ToString()) ? (double?)null : double.Parse(dic["赋分(主办)"].ToString());
                                     var info=  await SaveProblemScore(main, 0, (Guid)dicData["id"],real);
                                        //子表入库一次报错
                                        if (info is bool) 
                                        {
                                            if (!(bool)info) 
                                            {
                                                return "EER:" + info;
                                            }

                                        } 
                                    }
                                    if (dic["副办"]!=null)
                                    {
                                        var subList = dic["副办"].ToString();
                                        if (!string.IsNullOrEmpty(subList))
                                        {
                                            var sub = subList.Split("、");
                                            foreach (var item in sub)
                                            {
                                                var real = string.IsNullOrEmpty(dic["赋分(副办)"].ToString()) ? (double?)null : double.Parse(dic["赋分(副办)"].ToString());
                                                var info = await SaveProblemScore(item, 1, (Guid)dicData["id"], real);
                                                if (info is bool)
                                                {
                                                    if (!(bool)info)
                                                    {
                                                        return "EER:" + info;
                                                    }

                                                }
                                            }
                                        }
                                    }
                         
                                }
                                else
                                {
                                    return "EER:" + msg;
                                }
                            }
                            else
                            {
                                return "EER:" + msg;
                            }
                        }
                    }
                    if (!string.IsNullOrEmpty(errinfo))
                    {
                        return "EER:部分数据导入成功," + errinfo;
                    }
                    else
                    {
                        return "ok";
                    }
                }
            }
            catch (Exception ex)
            {
                return "EER:" + ex.Message;
            }
        }

        private async Task<string> AddOrUpdPositiveList(List<Dictionary<string, object>> dataList, List<string> title, UploadExcle pt)
        {
            try
            {
                using (var db = new NingBoServeContext())
                {
                    string errinfo = "";
                    //便利数据列表
                    foreach (var dic in dataList)
                    {
                        var updatemark = 0;//默认更新
                        if (pt.updatemark.HasValue)
                        {
                            updatemark = pt.updatemark.Value;
                        }
                        Dictionary<string, object> dicData = new Dictionary<string, object>();
                        //LawEnforcement i = new LawEnforcement();
                        var areaName = dic["区县"].ToString();
                        //目前临时性过滤，考虑最后行标题为空或者合计时
                        if (!string.IsNullOrEmpty(areaName) && areaName != "合计")
                        {
                            var year =int.Parse(dic["年度"].ToString());
                            //当存在更新标记时，对数据进行更新，否则直接入库
                            if (updatemark == 1)
                            {
                                //每张表唯一字段限死，因为要确定唯一数量，如果数量出来不唯一，则不做更新
                                //每张表唯一都不一样，所以暂时不做该字段处理，先限死，就算传近年来也需要任务判断唯一
                                //因为目前存了区县历史名称，所以不考虑id查询
                                var dbinfo = db.PositiveLists.Where(x => x.PositiveListAreaName == areaName && x.PositiveListYear == year).ToList();
                                if (dbinfo.Count() > 1)
                                {
                                    return "EER:"+areaName + "区域"+year +"年度存在多条数据，无法进行更新" + "/r/n";
                                }
                                else if (dbinfo.Count() == 1)
                                {
                                    //当只有一条记录时，同时，赋值记录id
                                    dicData.Add("rowState", "upd");
                                    dicData.Add("id", dbinfo.FirstOrDefault().PositiveListId);
                                }
                                else
                                {
                                    updatemark = 0;//当数据为空，标记改为新增
                                }
                            }

                            //根据标记，当数据入库不为更新时，增加新增标记和新id
                            if (updatemark != 1)
                            {
                                dicData.Add("rowState", "add");
                                dicData.Add("id", Guid.NewGuid());
                            }

                            dicData.Add("year", year);//年份
                            dicData.Add("team", dic["队伍组建情况"].ToString()=="有"?1:0);//队伍组建情况（0无组建1有组建）
                            dicData.Add("nurtureEnterprise", dic["正面清单及培育企业数量"]);//培育企业数
                            dicData.Add("serviceEnterprise", dic["当年服务企业数"]);//服务企业数
                            dicData.Add("problemFound", dic["服务治理抽查发现问题数"]);//发现问题数
                            dicData.Add("userName", pt.user);//用户
                            dicData.Add("userId", pt.userid);//用户id
                            var areaId = await areaInfoDal.GetAreaIdByName(areaName);
                            if (!areaId.HasValue)
                            {
                                errinfo += "在基础信息中找不到对应区域，区域名：" + areaName + "/r/n";
                            }
                            dicData.Add("areaId", areaId);//关联区域id
                            dicData.Add("areaName", areaName);//关联区域名称（录入时）
                            var jsonstr = JsonConvert.SerializeObject(dicData);
                            var json = JObject.Parse(jsonstr);
                            //处理数据，将数据转换成表数据，后期是不是可以考虑由配置文件来完成转换
                            var msg = await positiveListDal.AddOrUpdatePositiveList(json);
                            if (msg is bool)
                            {
                                if (!(bool)msg)
                                {
                                    //当返回为ture或者fales时
                                    return "EER:" + msg;
                                }
                            }
                            else
                            {
                                return "EER:" + msg;
                            }
                        }
                    }
                    if (!string.IsNullOrEmpty(errinfo))
                    {
                        return "EER:部分数据导入成功," + errinfo;
                    }
                    else
                    {
                        return "ok";
                    }
                }
            }
            catch (Exception ex)
            {
                return "EER:" + ex.Message;
            }
        }

        private async Task<string> AddOrUpdPetition(List<Dictionary<string, object>> dataList, List<string> title, UploadExcle pt)
        {
            try
            {
                using (var db = new NingBoServeContext())
                {
                    string errinfo = "";
                    //便利数据列表
                    foreach (var dic in dataList)
                    {
                        var updatemark = 0;//默认更新
                        if (pt.updatemark.HasValue)
                        {
                            updatemark = pt.updatemark.Value;
                        }
                        Dictionary<string, object> dicData = new Dictionary<string, object>();
                        //LawEnforcement i = new LawEnforcement();
                        var areaName = dic["区县"].ToString();
                        //目前临时性过滤，考虑最后行标题为空或者合计时
                        if (!string.IsNullOrEmpty(areaName) && areaName != "合计")
                        {
                            var timeStr =dic["时间（年月）"].ToString();
                            timeStr = timeStr.IndexOf("年") - timeStr.IndexOf("月") == -2 ? timeStr.Replace("年", "年0") : timeStr;
                            //var time = DateTime.ParseExact(dic["时间（年月）"].ToString(), "yyyy年MM月", CultureInfo.InvariantCulture, DateTimeStyles.None);//文件时间
                            var time = DateTime.ParseExact(timeStr, "yyyy年MM月", CultureInfo.InvariantCulture, DateTimeStyles.None);//文件时间
                            //当存在更新标记时，对数据进行更新，否则直接入库
                            if (updatemark == 1)
                            {
                                //每张表唯一字段限死，因为要确定唯一数量，如果数量出来不唯一，则不做更新
                                //每张表唯一都不一样，所以暂时不做该字段处理，先限死，就算传近年来也需要任务判断唯一
                                //因为目前存了区县历史名称，所以不考虑id查询
                                var dbinfo = db.Petitions.Where(x => x.PetitionAreaName == areaName && x.PetitionTime == time).ToList();
                                if (dbinfo.Count() > 1)
                                {
                                    return "EER:"+areaName + "区域" + time.Year + "年度存在多条数据，无法进行更新" + "/r/n";
                                }
                                else if (dbinfo.Count() == 1)
                                {
                                    //当只有一条记录时，同时，赋值记录id
                                    dicData.Add("rowState", "upd");
                                    dicData.Add("id", dbinfo.FirstOrDefault().PetitionId);
                                }
                                else
                                {
                                    updatemark = 0;//当数据为空，标记改为新增
                                }
                            }

                            //根据标记，当数据入库不为更新时，增加新增标记和新id
                            if (updatemark != 1)
                            {
                                dicData.Add("rowState", "add");
                                dicData.Add("id", Guid.NewGuid());
                            }

                            dicData.Add("time", time);//年份
                            dicData.Add("total", dic["信访总量/件"]);//信访总量/件
                            dicData.Add("repeat", dic["重复信访量/件"]);//重复信访量/件
                            dicData.Add("avgDuration", dic["信访平均办理时长/天"]);//平均办理时长/天
                            dicData.Add("quality", dic["信访办理质量（抽查通过率）"]);//信访办理质量（百分比）
                            dicData.Add("closedLoop", dic["信访问题未整改闭环/件"]);//信访问题未整个闭环/件
                            dicData.Add("disposalRate", dic["转执法平台处置率"]);//转执法平台处置率
                            dicData.Add("satisfactionRate", dic["信访满意率"]);//信访满意率
                            dicData.Add("userName", pt.user);//用户
                            dicData.Add("userId", pt.userid);//用户id
                            var areaId = await areaInfoDal.GetAreaIdByName(areaName);
                            if (!areaId.HasValue)
                            {
                                errinfo += "在基础信息中找不到对应区域，区域名：" + areaName + "/r/n";
                            }
                            dicData.Add("areaId", areaId);//关联区域id
                            dicData.Add("areaName", areaName);//关联区域名称（录入时）
                            var jsonstr = JsonConvert.SerializeObject(dicData);
                            var json = JObject.Parse(jsonstr);
                            //处理数据，将数据转换成表数据，后期是不是可以考虑由配置文件来完成转换
                            var msg = await petitionDal.AddOrUpdatePetition(json);
                            if (msg is bool)
                            {
                                if (!(bool)msg)
                                {
                                    //当返回为ture或者fales时
                                    return "EER:" + msg;
                                }
                            }
                            else
                            {
                                return "EER:" + msg;
                            }
                        }
                    }
                    if (!string.IsNullOrEmpty(errinfo))
                    {
                        return "EER:部分数据导入成功," + errinfo;
                    }
                    else
                    {
                        return "ok";
                    }
                }
            }
            catch (Exception ex)
            {
                return "EER:" + ex.Message;
            }
        }

        private async Task<string> AddOrUpdCaseEntry(List<Dictionary<string, object>> dataList, List<string> title, UploadExcle pt)
        {
            try
            {
                using (var db = new NingBoServeContext())
                {
                    string errinfo = "";
                    //便利数据列表
                    foreach (var dic in dataList)
                    {
                        var updatemark = 0;//默认更新
                        if (pt.updatemark.HasValue)
                        {
                            updatemark = pt.updatemark.Value;
                        }
                        Dictionary<string, object> dicData = new Dictionary<string, object>();
                        //LawEnforcement i = new LawEnforcement();
                        string areaName = dic["区县"].ToString();
                        //目前临时性过滤，考虑最后行标题为空或者合计时
                        if (!string.IsNullOrEmpty(areaName) && areaName != "合计")
                        {
                            var timeStr = dic["时间（年月）"].ToString();
                            timeStr = timeStr.IndexOf("年") - timeStr.IndexOf("月") == -2 ? timeStr.Replace("年", "年0") : timeStr;
                            //var time = DateTime.ParseExact(dic["时间（年月）"].ToString(), "yyyy年MM月", CultureInfo.InvariantCulture, DateTimeStyles.None);//文件时间
                            var time = DateTime.ParseExact(timeStr, "yyyy年MM月", CultureInfo.InvariantCulture, DateTimeStyles.None);//文件时间
                            //当存在更新标记时，对数据进行更新，否则直接入库
                            if (updatemark == 1)
                            {
                                //每张表唯一字段限死，因为要确定唯一数量，如果数量出来不唯一，则不做更新
                                //每张表唯一都不一样，所以暂时不做该字段处理，先限死，就算传近年来也需要任务判断唯一
                                //因为目前存了区县历史名称，所以不考虑id查询
                                var dbinfo = db.CaseEntries.Where(x => x.CaseEntryAreaName == areaName && x.CaseEntryTime == time).ToList();
                                if (dbinfo.Count() > 1)
                                {
                                    return "EER:"+areaName + "区域" + time.Year +"年"+time.Month + "月存在多条数据，无法进行更新" + "/r/n";
                                }
                                else if (dbinfo.Count() == 1)
                                {
                                    //当只有一条记录时，同时，赋值记录id
                                    dicData.Add("rowState", "upd");
                                    dicData.Add("id", dbinfo.FirstOrDefault().CaseEntryId);
                                }
                                else
                                {
                                    updatemark = 0;//当数据为空，标记改为新增
                                }
                            }

                            //根据标记，当数据入库不为更新时，增加新增标记和新id
                            if (updatemark != 1)
                            {
                                dicData.Add("rowState", "add");
                                dicData.Add("id", Guid.NewGuid());
                            }

                            dicData.Add("time", time);//上报时间
                            dicData.Add("lawEnforcementAgencies", dic["执法机构数量（个）"]);//执法机构数量(个)
                            dicData.Add("reportingAgency", dic["上报机构数量（个）"]);//上报机构数量(个)
                            dicData.Add("lawEnforcementOfficers", dic["执法人员数量（名）"]);//执法人员数量(人)
                            dicData.Add("institutionProportion", dic["上报检查数据机构占比（%）"]);//上报检查数据机构占比(百分比)
                            dicData.Add("inspectionRecords", dic["上报执法检查记录（条）"]);//上报执法检查记录(条)
                            dicData.Add("reportPerCapita", dic["人均上报数量（条）"]);//人均上报数量(条)
                            dicData.Add("numberOfPeople", dic["出动人数"]);//出动人数
                            dicData.Add("visits", dic["出动人次"]);//出动人次
                            dicData.Add("activeRate", dic["执法人员活跃率（%）"]);//执法人员活跃率(百分比)
                            dicData.Add("questions", dic["发现问题数量（个）"]);//发现问题数量(个)
                            dicData.Add("questionsProportion", dic["问题占比（%）"]);//问题占比(百分比)
                            dicData.Add("questionsAvg", dic["人均发现问题数量（个）"]);//人均发现问题数量(个)
                            dicData.Add("remark", dic["备注"].ToString());//备注
                            dicData.Add("userName", pt.user);//用户
                            dicData.Add("userId", pt.userid);//用户id
                            var areaId = await areaInfoDal.GetAreaIdByName(areaName);
                            if (!areaId.HasValue)
                            {
                                errinfo += "在基础信息中找不到对应区域，区域名：" + areaName + "/r/n";
                            }
                            dicData.Add("areaId", areaId);//关联区域id
                            dicData.Add("areaName", areaName);//关联区域名称（录入时）
                            var jsonstr = JsonConvert.SerializeObject(dicData);
                            var json = JObject.Parse(jsonstr);
                            //处理数据，将数据转换成表数据，后期是不是可以考虑由配置文件来完成转换
                            var msg = await caseEntryDal.AddOrUpdateCaseEntry(json);
                            if (msg is bool)
                            {
                                if (!(bool)msg)
                                {
                                    //当返回为ture或者fales时
                                    return "EER:" + msg;
                                }
                            }
                            else
                            {
                                return "EER:" + msg;
                            }
                        }
                    }
                    if (!string.IsNullOrEmpty(errinfo))
                    {
                        return "EER:部分数据导入成功," + errinfo;
                    }
                    else
                    {
                        return "ok";
                    }
                }
            }
            catch (Exception ex)
            {
                return "EER:" + ex.Message;
            }
        }

        private async Task<string> AddOrUpdEvaluate(List<Dictionary<string, object>> dataList, List<string> title, UploadExcle pt)
        {
            try
            {
                using (var db = new NingBoServeContext())
                {
                    string errinfo = "";
                    //便利数据列表
                    foreach (var dic in dataList)
                    {
                        var updatemark = 0;//默认更新
                        if (pt.updatemark.HasValue)
                        {
                            updatemark = pt.updatemark.Value;
                        }
                        Dictionary<string, object> dicData = new Dictionary<string, object>();
                        //LawEnforcement i = new LawEnforcement();
                        string areaName = dic["区县"].ToString();
                        //目前临时性过滤，考虑最后行标题为空或者合计时
                        if (!string.IsNullOrEmpty(areaName) && areaName != "合计")
                        {
                            var timeStr = dic["时间（年月）"].ToString();
                            timeStr = timeStr.IndexOf("年") - timeStr.IndexOf("月") == -2 ? timeStr.Replace("年", "年0") : timeStr;
                            //var time = DateTime.ParseExact(dic["时间（年月）"].ToString(), "yyyy年MM月", CultureInfo.InvariantCulture, DateTimeStyles.None);//文件时间
                            var time = DateTime.ParseExact(timeStr, "yyyy年MM月", CultureInfo.InvariantCulture, DateTimeStyles.None);//文件时间
                            //当存在更新标记时，对数据进行更新，否则直接入库
                            if (updatemark == 1)
                            {
                                //每张表唯一字段限死，因为要确定唯一数量，如果数量出来不唯一，则不做更新
                                //每张表唯一都不一样，所以暂时不做该字段处理，先限死，就算传近年来也需要任务判断唯一
                                //因为目前存了区县历史名称，所以不考虑id查询
                                var dbinfo = db.Evaluates.Where(x => x.EvaluateAreaName == areaName && x.EvaluateTime == time).ToList();
                                if (dbinfo.Count() > 1)
                                {
                                    return "EER:"+areaName + "区域" + time.Year + "年" + time.Month + "月存在多条数据，无法进行更新" + "/r/n";
                                }
                                else if (dbinfo.Count() == 1)
                                {
                                    //当只有一条记录时，同时，赋值记录id
                                    dicData.Add("rowState", "upd");
                                    dicData.Add("id", dbinfo.FirstOrDefault().EvaluateId);
                                }
                                else
                                {
                                    updatemark = 0;//当数据为空，标记改为新增
                                }
                            }

                            //根据标记，当数据入库不为更新时，增加新增标记和新id
                            if (updatemark != 1)
                            {
                                dicData.Add("rowState", "add");
                                dicData.Add("id", Guid.NewGuid());
                            }

                            dicData.Add("time", time);//上报时间
                            dicData.Add("real", dic["得分"]);//得分
                            dicData.Add("title", getTitleNum(dic["三级指标"].ToString()));//三级指标（0：双随机抽查专项稽查评估值1：案卷稽查发现问题数）
                            dicData.Add("timeType", getYearType(time));//时间类别（0上半年，1下半年）
                            dicData.Add("reason", dic["扣分原因"]);//扣分原因
                            dicData.Add("userName", pt.user);//用户
                            dicData.Add("userId", pt.userid);//用户id
                            var areaId = await areaInfoDal.GetAreaIdByName(areaName);
                            if (!areaId.HasValue)
                            {
                                errinfo += "在基础信息中找不到对应区域，区域名：" + areaName + "/r/n";
                            }
                            dicData.Add("areaId", areaId);//关联区域id
                            dicData.Add("areaName", areaName);//关联区域名称（录入时）
                            var jsonstr = JsonConvert.SerializeObject(dicData);
                            var json = JObject.Parse(jsonstr);
                            //处理数据，将数据转换成表数据，后期是不是可以考虑由配置文件来完成转换
                            var msg = await evaluateDal.AddOrUpdateEvaluate(json);
                            if (msg is bool)
                            {
                                if (!(bool)msg)
                                {
                                    //当返回为ture或者fales时
                                    return "EER:" + msg;
                                }
                            }
                            else
                            {
                                return "EER:" + msg;
                            }
                        }
                    }
                    if (!string.IsNullOrEmpty(errinfo))
                    {
                        return "EER:部分数据导入成功," + errinfo;
                    }
                    else
                    {
                        return "ok";
                    }
                }
            }
            catch (Exception ex)
            {
                return "EER:" + ex.Message;
            }
        }

        private async Task<string> AddOrUpdateEnvSafety(List<Dictionary<string, object>> dataList, List<string> title, UploadExcle pt)
        {
            try
            {
                using (var db = new NingBoServeContext())
                {
                    string errinfo = "";
                    //便利数据列表
                    foreach (var dic in dataList)
                    {
                        var updatemark = 0;//默认更新
                        if (pt.updatemark.HasValue)
                        {
                            updatemark = pt.updatemark.Value;
                        }
                        Dictionary<string, object> dicData = new Dictionary<string, object>();
                        var areaName = dic["区县"].ToString();
                        if (!string.IsNullOrEmpty(areaName))
                        {
                            var timeStr = dic["时间（年月）"].ToString();
                            timeStr = timeStr.IndexOf("年") - timeStr.IndexOf("月") == -2 ? timeStr.Replace("年", "年0") : timeStr;
                            var time = DateTime.ParseExact(timeStr, "yyyy年MM月", CultureInfo.InvariantCulture, DateTimeStyles.None);//文件时间
                            var keyRiskSource = int.Parse((dic["重点风险源"]??"0").ToString());
                            var keyRiskNum= int.Parse((dic["重点风险源隐患数"] ?? "0").ToString());
                            var abarbeitungNum= int.Parse((dic["整改完成数"] ?? "0").ToString());
                            var abarbeitungRate = decimal.Parse((dic["整改完成率"] ?? "0").ToString().Replace("%","").Trim());

                            //当存在更新标记时，对数据进行更新，否则直接入库
                            if (updatemark == 1)
                            {
                                //每张表唯一字段限死，因为要确定唯一数量，如果数量出来不唯一，则不做更新
                                //每张表唯一都不一样，所以暂时不做该字段处理，先限死，就算传近年来也需要任务判断唯一
                                //因为目前存了区县历史名称，所以不考虑id查询
                                var dbinfo = db.EnvSafetys.Where(x => x.EnvSafetyAreaName == areaName && x.EnvSafetyTime == time).ToList();
                                if (dbinfo.Count() > 1)
                                {
                                    return "EER:"+areaName + "区域" + time + ",环境安全评估值存在多条数据，无法进行更新" + "/r/n";
                                }
                                else if (dbinfo.Count() == 1)
                                {
                                    //当只有一条记录时，同时，赋值记录id
                                    dicData.Add("rowState", "upd");
                                    dicData.Add("id", dbinfo.FirstOrDefault().EnvSafetyId);
                                }
                                else
                                {
                                    updatemark = 0;//当数据为空，标记改为新增
                                }
                            }

                            //根据标记，当数据入库不为更新时，增加新增标记和新id
                            if (updatemark != 1)
                            {
                                dicData.Add("rowState", "add");
                                dicData.Add("id", Guid.NewGuid());
                            }

                            dicData.Add("time", time);//类别
                            dicData.Add("keyRiskSource", keyRiskSource);
                            dicData.Add("keyRiskNum", keyRiskNum);
                            dicData.Add("abarbeitungNum", abarbeitungNum);
                            dicData.Add("abarbeitungRate", abarbeitungRate);
                            dicData.Add("userName", pt.user);//用户
                            dicData.Add("userId", pt.userid);//用户id
                            var areaId = await areaInfoDal.GetAreaIdByName(areaName);
                            if (!areaId.HasValue)
                            {
                                errinfo += "在基础信息中找不到对应区域，区域名：" + areaName + "/r/n";
                            }
                            dicData.Add("areaId", areaId);//关联区域id
                            dicData.Add("areaName", areaName);//关联区域名称（录入时）
                            var jsonstr = JsonConvert.SerializeObject(dicData);
                            var json = JObject.Parse(jsonstr);
                            //处理数据，将数据转换成表数据，后期是不是可以考虑由配置文件来完成转换
                            var msg = await envSafetyDal.AddOrUpdateEnvSafety(json);
                            if (msg is bool)
                            {
                                if (!(bool)msg)
                                {
                                    //当返回为ture或者fales时
                                    return "EER:" + msg;
                                }
                            }
                            else
                            {
                                return "EER:" + msg;
                            }
                        }
                    }
                    if (!string.IsNullOrEmpty(errinfo))
                    {
                        return "EER:部分数据导入成功," + errinfo;
                    }
                    else
                    {
                        return "ok";
                    }
                }
            }
            catch (Exception ex)
            {
                return "EER:" + ex.Message;
            }
        }
        private async Task<string> AddOrUpdateAutoMonNum(List<Dictionary<string, object>> dataList, List<string> title, UploadExcle pt)
        {
            try
            {
                using (var db = new NingBoServeContext())
                {
                    string errinfo = "";
                    //便利数据列表
                    foreach (var dic in dataList)
                    {
                        var updatemark = 0;//默认更新
                        if (pt.updatemark.HasValue)
                        {
                            updatemark = pt.updatemark.Value;
                        }
                        Dictionary<string, object> dicData = new Dictionary<string, object>();
                        var areaName = dic["区县"].ToString();
                        if (!string.IsNullOrEmpty(areaName))
                        {
                            var quarter = int.Parse(dic["季度"].ToString());//文件时间
                            var timestr =dic["填报时间（年）"].ToString();//文件时间
                            var time = new DateTime();
                            switch (quarter) {
                                case 1:
                                    time = DateTime.Parse(timestr + "-1-1");
                                    break;
                                case 2:
                                    time = DateTime.Parse(timestr + "-4-1");
                                    break;
                                case 3:
                                    time = DateTime.Parse(timestr + "-7-1");
                                    break;
                                case 4:
                                    time = DateTime.Parse(timestr + "-10-1");
                                    break;
                            }
                            var siteNum = int.Parse((dic["自动监控站点数"] ?? "0").ToString());
                            var validSiteNum = int.Parse((dic["数据传输有效站点数"] ?? "0").ToString());  //有效站点数
                            var overHandleNum = int.Parse((dic["超标督办数/件"] ?? "0").ToString());  //超标督办数/件
                            //var manageNum = int.Parse((dic["超标督办件办理数"] ?? "0").ToString());  //超标督办件办理数
                            var endNum = int.Parse((dic["超标督办现场检查数"] ?? "0").ToString());  //超标督办现场检查数
                            var warningNum = int.Parse((dic["自动监控超标报警数"] ?? "0").ToString());  //自动监控超标报警数
                            var inspectNum = int.Parse((dic["超标报警现场检查数"] ?? "0").ToString());  //超标报警现场检查数
                            var unfinishedNum = int.Parse((dic["督办未完成数量"] ?? "0").ToString());  //未完成数
                            var severityPartNum = int.Parse((dic["严重超标部督办数"] ?? "0").ToString());  //严重超标部督办数
                            var severityProvinceNum = int.Parse((dic["严重超标省督办数"] ?? "0").ToString());  //严重超标省督办数
                            var monitoringNum = int.Parse((dic["视频监控异常数"] ?? "0").ToString());  //视频监控异常数

                            //当存在更新标记时，对数据进行更新，否则直接入库
                            if (updatemark == 1)
                            {
                                //每张表唯一字段限死，因为要确定唯一数量，如果数量出来不唯一，则不做更新
                                //每张表唯一都不一样，所以暂时不做该字段处理，先限死，就算传近年来也需要任务判断唯一
                                //因为目前存了区县历史名称，所以不考虑id查询
                                var dbinfo = db.AutoMonNums.Where(x => x.AutoMonNumAreaName == areaName && x.AutoMonNumTime.Year == time.Year&&x.AutoMonNumQuarter==quarter).ToList();
                                if (dbinfo.Count() > 1)
                                {
                                    return "EER:"+areaName + "区域" + time + ",自动监控查处数存在多条数据，无法进行更新" + "/r/n";
                                }
                                else if (dbinfo.Count() == 1)
                                {
                                    //当只有一条记录时，同时，赋值记录id
                                    dicData.Add("rowState", "upd");
                                    dicData.Add("id", dbinfo.FirstOrDefault().AutoMonNumId);
                                }
                                else
                                {
                                    updatemark = 0;//当数据为空，标记改为新增
                                }
                            }

                            //根据标记，当数据入库不为更新时，增加新增标记和新id
                            if (updatemark != 1)
                            {
                                dicData.Add("rowState", "add");
                                dicData.Add("id", Guid.NewGuid());
                            }

                            dicData.Add("time", time);
                            dicData.Add("quarter", quarter);
                            dicData.Add("siteNum", siteNum);
                            dicData.Add("validSiteNum", validSiteNum);
                            dicData.Add("overHandleNum", overHandleNum);
                            dicData.Add("endNum", endNum);
                            dicData.Add("warningNum", warningNum);
                            dicData.Add("inspectNum", inspectNum);
                            dicData.Add("unfinishedNum", unfinishedNum);
                            dicData.Add("severityPartNum", severityPartNum);
                            dicData.Add("severityProvinceNum", severityProvinceNum);
                            dicData.Add("monitoringNum", monitoringNum);
                            dicData.Add("userName", pt.user);//用户
                            dicData.Add("userId", pt.userid);//用户id
                            var areaId = await areaInfoDal.GetAreaIdByName(areaName);
                            if (!areaId.HasValue)
                            {
                                errinfo += "在基础信息中找不到对应区域，区域名：" + areaName + "/r/n";
                            }
                            dicData.Add("areaId", areaId);//关联区域id
                            dicData.Add("areaName", areaName);//关联区域名称（录入时）
                            var jsonstr = JsonConvert.SerializeObject(dicData);
                            var json = JObject.Parse(jsonstr);
                            //处理数据，将数据转换成表数据，后期是不是可以考虑由配置文件来完成转换
                            var msg = await autoMonNumDal.AddOrUpdateAutoMonNum(json);
                            if (msg is bool)
                            {
                                if (!(bool)msg)
                                {
                                    //当返回为ture或者fales时
                                    return "EER:" + msg;
                                }
                            }
                            else
                            {
                                return "EER:" + msg;
                            }
                        }
                    }
                    if (!string.IsNullOrEmpty(errinfo))
                    {
                        return "EER:部分数据导入成功," + errinfo;
                    }
                    else
                    {
                        return "ok";
                    }
                }
            }
            catch (Exception ex)
            {
                return "EER:" + ex.Message;
            }
        }

        private async Task<string> AddOrUpdateSpecialProblem(List<Dictionary<string, object>> dataList, List<string> title, UploadExcle pt)
        {
            try
            {
                using (var db = new NingBoServeContext())
                {
                    string errinfo = "";
                    //便利数据列表
                    foreach (var dic in dataList)
                    {
                        var updatemark = 0;//默认更新
                        if (pt.updatemark.HasValue)
                        {
                            updatemark = pt.updatemark.Value;
                        }
                        Dictionary<string, object> dicData = new Dictionary<string, object>();
                        var areaName = dic["区县"].ToString();
                        if (!string.IsNullOrEmpty(areaName))
                        {
                            var timeStr = dic["时间（年月日）"].ToString();
                            timeStr = timeStr.IndexOf("年") - timeStr.IndexOf("月") == -2 ? timeStr.Replace("年", "年0") : timeStr;
                            timeStr = timeStr.IndexOf("月") - timeStr.IndexOf("日") == -2 ? timeStr.Replace("月", "月0") : timeStr;
                            var time = DateTime.ParseExact(timeStr, "yyyy年MM月dd日", CultureInfo.InvariantCulture, DateTimeStyles.None);//文件时间
                            var problemFound = dic["发现环境问题"].ToString();
                            var planName = dic["专项行动名称"].ToString();
                            var enterprise = dic["企业名称"].ToString();
                            var problemType = getProblemType(dic["问题类型"].ToString());
                            var fileCase = dic["是否立案处罚"].ToString()=="是"?1:0;
                            var caseType = getCaseType(dic["是否属于五类案件"].ToString());
                            //当存在更新标记时，对数据进行更新，否则直接入库
                            if (updatemark == 1)
                            {
                                //每张表唯一字段限死，因为要确定唯一数量，如果数量出来不唯一，则不做更新
                                //每张表唯一都不一样，所以暂时不做该字段处理，先限死，就算传近年来也需要任务判断唯一
                                //因为目前存了区县历史名称，所以不考虑id查询
                                var dbinfo = db.SpecialProblems.Where(x => x.SpecialProblemAreaName == areaName &&
                                x.SpecialProblemTime == time&& x.SpecialProblemPlanName== planName&&
                                x.SpecialProblemEnterprise==enterprise&& x.SpecialProblemProblemType==problemType&&
                                x.SpecialProblemFileCase==fileCase&& x.SpecialProblemCaseType==caseType&&
                                x.SpecialProblemProblemFound== problemFound
                                ).ToList();
                                if (dbinfo.Count() > 1)
                                {
                                    return "EER:"+areaName + "区域" + time +"时间"+ planName+enterprise+"企业"+ "存在多条数据，无法进行更新" + "/r/n";
                                }
                                else if (dbinfo.Count() == 1)
                                {
                                    //当只有一条记录时，同时，赋值记录id
                                    dicData.Add("rowState", "upd");
                                    dicData.Add("id", dbinfo.FirstOrDefault().SpecialProblemId);
                                }
                                else
                                {
                                    updatemark = 0;//当数据为空，标记改为新增
                                }
                            }

                            //根据标记，当数据入库不为更新时，增加新增标记和新id
                            if (updatemark != 1)
                            {
                                dicData.Add("rowState", "add");
                                dicData.Add("id", Guid.NewGuid());
                            }

                            dicData.Add("time", time);//类别
                            dicData.Add("planName", planName);//专项行动计划名称
                            dicData.Add("enterprise", enterprise);//企业名称
                            dicData.Add("problemFound", !string.IsNullOrEmpty(dic["发现环境问题"].ToString())? dic["发现环境问题"]: null);//发现环境问题
                            dicData.Add("problemType", problemType);//问题类型(0涉水，1涉气，2管理，3其他，4涉固废)
                            dicData.Add("fileCase", fileCase);//是否立案处罚(0否,1是)
                            dicData.Add("reason",!string.IsNullOrEmpty(dic["处罚案由"].ToString()) ? dic["处罚案由"] : null);//处罚理由
                            dicData.Add("amount", !string.IsNullOrEmpty(dic["处罚金额（万）"].ToString()) ? dic["处罚金额（万）"] : null);//处罚金额
                            dicData.Add("caseType", caseType);//是否属于五类案件（-1:否,0：按日记罚，1：查封扣押，2：停产停线，3：行政拘留，4环境犯罪）
                            dicData.Add("measure", !string.IsNullOrEmpty(dic["整改措施"].ToString()) ? dic["整改措施"] : null);//整改措施
                            dicData.Add("rectification", !string.IsNullOrEmpty(dic["是否整改完毕"].ToString()) ? (dic["是否整改完毕"].ToString()=="是"?1:0) : null);//是否整改完毕(0否,1是) 
                            var timeLimitStr = dic["整改期限"].ToString();
                            if (!string.IsNullOrEmpty(timeLimitStr))
                            {
                                timeLimitStr = timeLimitStr.IndexOf("年") - timeLimitStr.IndexOf("月") == -2 ? timeLimitStr.Replace("年", "年0") : timeLimitStr;
                                timeLimitStr = timeLimitStr.IndexOf("月") - timeLimitStr.IndexOf("日") == -2 ? timeLimitStr.Replace("月", "月0") : timeLimitStr;
                                var timeLimit = DateTime.ParseExact(timeLimitStr, "yyyy年MM月dd日", CultureInfo.InvariantCulture, DateTimeStyles.None);//文件时间
                                dicData.Add("timeLimit", timeLimit);//整改期限
                            }
                            else
                            {
                                dicData.Add("timeLimit", null);//整改期限
                            }
                            dicData.Add("userName", pt.user);//用户
                            dicData.Add("userId", pt.userid);//用户id

                            var areaId = await areaInfoDal.GetAreaIdByName(areaName);
                            if (!areaId.HasValue)
                            {
                                errinfo += "在基础信息中找不到对应区域，区域名：" + areaName + "/r/n";
                            }
                            dicData.Add("areaId", areaId);//关联区域id
                            dicData.Add("areaName", areaName);//关联区域名称（录入时）
                            var jsonstr = JsonConvert.SerializeObject(dicData);
                            var json = JObject.Parse(jsonstr);
                            //处理数据，将数据转换成表数据，后期是不是可以考虑由配置文件来完成转换
                            var msg = await specialProblemDal.AddOrUpdateSpecialProblem(json);
                            if (msg is bool)
                            {
                                if (!(bool)msg)
                                {
                                    //当返回为ture或者fales时
                                    return "EER:" + msg;
                                }
                            }
                            else
                            {
                                return "EER:" + msg;
                            }
                        }
                    }
                    if (!string.IsNullOrEmpty(errinfo))
                    {
                        return "EER:部分数据导入成功," + errinfo;
                    }
                    else
                    {
                        return "ok";
                    }
                }
            }
            catch (Exception ex)
            {
                return "EER:" + ex.Message;
            }
        }
        #endregion

        #region 子表数据入库
        /// <summary>
        /// 入库环境问题子表打分数据
        /// </summary>
        /// <param name="Name">用户姓名</param>
        /// <param name="type">对应打分用户类型（0:主办人1: 副办人）</param>
        /// <param name="mainid">主表id（环境问题id）</param>
        /// <param name="real">得分</param>
        /// <returns></returns>
        private async Task<object> SaveProblemScore(string Name,int type,Guid mainid, double? real)
        {
            try
            {
                using (var db = new NingBoServeContext())
                {
                    ProblemScore scoresData = new ProblemScore();
                    var userInfo = db.Users.Where(x => x.UserName == Name).ToList();
                    if (userInfo.Count()>1)
                    {
                        return "EER:"+Name+"用户名重复，存在多条记录";
                    }
                    //查询主办数据是否存在
                    var dataInfo = db.ProblemScores.Where(x => x.ProblemScoreProblemId == mainid && x.ProblemScoreUserOldName == Name&&
                    x.ProblemScoreUserType==type).ToList();
                    if (dataInfo.Count() == 1)
                    {
                        scoresData.ProblemScoreId= dataInfo.FirstOrDefault().ProblemScoreId;
                    }
                    else if (dataInfo.Count() < 1)
                    {
                        scoresData.ProblemScoreId= Guid.NewGuid();
                    }
                    scoresData.ProblemScoreUserType = type;//对应打分用户类型（0:主办人1: 副办人）
                    scoresData.ProblemScoreUserId = userInfo.FirstOrDefault().UserId;//关联用户id
                    scoresData.ProblemScoreUserOldName = Name;//任务创建时，用户名称(新增)
                    scoresData.ProblemScoreProblemId = mainid;//问题记录id
                    scoresData.ProblemScoreReal =(decimal?) real;//问题实际得分
                    var subInfo = await problemScoreDal.AddOrUpdateProblemScore(scoresData);
                    return subInfo;
                }
            }
            catch (Exception ex)
            {
                return "EER:" + ex.Message;
            }

        }
        #endregion

        #region 转换工具
        /// <summary>
        /// 根据案件类型文字转换为案件类型编号
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static int getCaseType(string str)
        {
            switch (str)
            {
                //五类案件类（0：按日记罚，1：查封扣押，2：停产限产，3：行政拘留，4环境犯罪）
                case "按日记罚":
                    return 0;
                case "按日计罚":
                    return 0;
                case "查封扣押":
                    return 1;
                case "停产限产":
                    return 2;
                case "行政拘留":
                    return 3;
                case "环境犯罪":
                    return 4;
                case "否":
                    return -1;
                default:
                    return -999;
            }
        }

        /// <summary>
        /// 根据加减分类型文字转换
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static int getPlusminusGradeType(string str)
        {
            switch (str)
            {
                case "优化创新评估值":
                    return 0;
                case "部、省、市、派员评估值":
                    return 1;
                case "典型案例录用和大案要案查处值":
                    return 2;
                case "执法机构规范化建设值":
                    return 3;
                case "执法干部违纪案件数":
                    return 4;
                case "有奖举报案件数":
                    return 5;
                case "执法大练兵评估值":
                    return 6;
                case "行政处罚争议案件数":
                    return 7;
                default:
                    return -999;
            }

        }
        
        /// <summary>
        /// 根据加减分类型文字转换
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static int getTheExposureType(string str)
        {
            switch (str)
            {
               
                case "部限批或挂牌-3":
                    return 1;
                case "省限批或挂牌-2":
                    return 2;
                case "被中央曝光或批示-3":
                    return 3;
                case "被省曝光或批示-2":
                    return 4;
                case "被市曝光或批示-1":
                    return 5;
                default:
                    return -999;

            }

        }

        /// <summary>
        /// 根据拟处理意见转换为拟处理编号
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static int getSuggestion(string str)
        {
            switch (str)
            {
                //拟处理意见(0:移交立案、1移交整改、2:市局立案、3:移交进一步调查)
                case "移交立案":
                    return 0;
                case "移交整改":
                    return 1;
                case "市局立案":
                    return 2;
                case "移交进一步调查":
                    return 3;
                 default:
                    return -999;
            }

        }

        /// <summary>
        /// 根据三级指标转换指标编号
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static int getTitleNum(string str)
        {
            switch (str)
            {
                //三级指标，因为是下拉，所以做对应（0：双随机抽查专项稽查评估值1：案卷稽查发现问题数）
                case "双随机抽查专项稽查评估值":
                    return 0;
                case "案卷稽查发现问题数":
                    return 1;
                default:
                    return -999;
            }

        }

        /// <summary>
        /// 根据日期获取属于上半年还是下半年标记
        /// </summary>
        /// <param name="time"></param>
        /// <returns></returns>
        public static int getYearType(DateTime time) 
        {
            if (time.Month<7)
            {
                return 0;
            }
            else
            {
                return 1;
            }
        }

        /// <summary>
        /// 根据问题类型转换类型编号
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static int getProblemType(string str)
        {
            switch (str)
            {
                //问题类型(0涉水，1涉气，2管理，3其他，4涉固废)
                case "涉水":
                    return 0;
                case "涉气":
                    return 1;
                case "管理":
                    return 2;
                case "其他":
                    return 3;
                case "涉固废":
                    return 4;
                default:
                    return -999;
            }
        }


        #endregion

    }

    /// <summary>
    /// 模板文件定义
    /// </summary>
    public class DowloadExcel
    {
        /// <summary>
        /// 模板名称
        /// </summary>
        public string tempname { get; set; }
        /// <summary>
        /// 文件编号
        /// </summary>
        public string code { get; set; }
        /// <summary>
        /// 业务类型
        /// </summary>
        public int subtype { get; set; }
        /// <summary>
        /// 存储相对路径
        /// </summary>
        public string url { get; set; }
        /// <summary>
        /// 排序
        /// </summary>
        public int sort { get; set; }
    }

    /// <summary>
    /// 导入文件参数定义
    /// </summary>
    public class UploadExcle
    {
        /// <summary>
        /// 上传文件信息
        /// </summary>
        public IFormFile files { get; set; }
        /// <summary>
        /// 模板名称，根据下载列表种模板名称传递:必填
        /// </summary>
        public string tempname { get; set; }
        /// <summary>
        /// 模板编号
        /// </summary>
        public string code { get; set; }

        /// <summary>
        ///当前导入的用户ID:必填
        /// </summary>
        public Guid? userid { get; set; }
        /// <summary>
        /// 当前登录的用户姓名
        /// </summary>
        public string user { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string remark { get; set; }
        /// <summary>
        /// 是否更新，必传
        /// </summary>
        public int? updatemark { get; set; } = 0;
    }

    /// <summary>
    /// 定义导入文件表头验证
    /// </summary>
    public class ExcleType
    {
        /// <summary>
        /// 模板名称
        /// </summary>
        public string Tempname { get; set; }
        /// <summary>
        /// 文件编号
        /// </summary>
        public string Code { get; set; }
        /// <summary>
        /// 文件标题
        /// </summary>
        public List<string> Titles { get; set; }
        /// <summary>
        /// 数据内容核对
        /// </summary>
        public List<string> CheckVal { get; set; }
        /// <summary>
        /// 数据唯一列，类似于唯一索引字段
        /// </summary>
        public List<string> UniqueColumn { get; set; }
        /// <summary>
        /// 文件标题开始行
        /// </summary>
        public int TRowStart { get; set; }
        /// <summary>
        /// 文件标题开始列
        /// </summary>
        public int TColStart { get; set; }
        /// <summary>
        /// 文件标题结束列
        /// </summary>
        public int TColEnd { get; set; }

        /// <summary>
        /// 导入数据开始行
        /// </summary>
        public int VRowStart { get; set; }

        /// <summary>
        /// 导入数据开始列
        /// </summary>
        public int VColStart { get; set; }
        /// <summary>
        /// 导入数据结束列
        /// </summary>
        public int VColEnd { get; set; }

        /// <summary>
        /// 导入数据时间所在列
        /// </summary>
        public int VTimeCol { get; set; }
    }


}
