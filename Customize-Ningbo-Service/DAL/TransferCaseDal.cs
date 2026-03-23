using Customize_Ningbo_Service.Models.DataModels;
using Customize_Ningbo_Service.Models.Tool;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Customize_Ningbo_Service.DAL
{
    /// <summary>
    /// 移交问题
    /// </summary>
    public class TransferCaseDal
    {
        private NingBoServeContext dbContext;
        /// <summary>
        /// 初始化数据库链接
        /// </summary>
        /// <param name="dbContext"></param>
        public TransferCaseDal(NingBoServeContext dbContext)
        {
            this.dbContext = dbContext;
        }

        #region 新增

        /// <summary>
        /// 新增问题
        /// </summary>
        /// <param name="model">整改数据</param>
        /// <returns></returns>
        public async Task<object> Add(TransferCaseAddModel model)
        {
            //主表新增
            TransferCase TransferCaseInfo = new TransferCase();
            TransferCaseInfo = model;
            TransferCaseInfo.State = 0;
            TransferCaseInfo.CreateTime = DateTime.Now;
            TransferCaseInfo.CreateId = model.UserId;
            TransferCaseInfo.CreateUser = model.UserName;
            dbContext.TransferCases.Add(TransferCaseInfo);           
            await dbContext.SaveChangesAsync();
            return new { State = true, Msg = "新增成功", guid = model.Id };
        }
        #endregion 新增

        #region 修改
        /// <summary>
        /// 修改问题信息
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<object> Update(TransferCaseAddModel model)
        {
            //主表修改
            var obj = await dbContext.TransferCases.FindAsync(model.Id);
            if (obj == null)
            {
                return new { State = false, Msg = "修改失败，未找到该条记录", guid = model.Id };
            }
            //obj = model;
            obj.AreaId = model.AreaId;
            obj.AreaName = model.AreaName;
            obj.Department = model.Department;
            obj.ProblemSource = model.ProblemSource;
            obj.EnterpriseName = model.EnterpriseName;
            obj.CheckTime = model.CheckTime;
            obj.HandlingComments = model.HandlingComments;
            obj.FoundProblem = model.FoundProblem;
            obj.ResponseTime = model.ResponseTime;
            obj.WarningTime = model.WarningTime;
            obj.UpdateTime = DateTime.Now;
            obj.UpdateId = model.UserId;
            obj.UpdateUser = model.UserName;
            await dbContext.SaveChangesAsync();
            return new { State = true, Msg = "修改成功", guid = model.Id };
        }

        #endregion 修改

        #region 删除

        /// <summary>
        /// 删除问题
        /// </summary>
        /// <param name="ids">问题id</param>
        /// <returns>True/False</returns>
        public async Task<bool> Delete(List<Guid> ids)
        {
            foreach (var id in ids)
            {
                await dbContext.TransferCases.DeleteById(id);           
                await dbContext.SaveChangesAsync();
                //删除附件
                var fileIdList = dbContext.UploadFiles.Where(x => x.UploadFilesAssociateId == id).Select(x => x.UploadFilesAssociateId).ToList();
                if (fileIdList.Count > 0)
                {
                    foreach (var fileId in fileIdList)
                    {
                        await dbContext.UploadFiles.TryGetById(fileId, f =>
                        {
                            Models.Tool.FileHelper.DeleteFile(f.UploadFilesPath);
                            dbContext.Remove(f);
                            dbContext.SaveChanges();
                        });
                    }
                }
            }
            return true;
        }
        #endregion 删除

        #region 获取详情
        /// <summary>
        /// 获取问题详情,带上传文件信息
        /// </summary>
        /// <param name="id">整改进程id</param>
        /// <returns></returns>
        public async Task<object> GetDetail(Guid id)
        {
            TransferCaseDetailModel Detail = new TransferCaseDetailModel();
            var Info = await dbContext.TransferCases.FindAsync(id);
            //将父级数据赋值给子级
            CopyToChild(Info, Detail);
            //附件列表
            Detail.FileList = await dbContext.UploadFiles.Where(x => x.UploadFilesAssociateId == id).Select(x => new { Id=x.UploadFilesId, Name=x.UploadFilesName, FileType=x.UploadFilesFileType,Size=x.UploadFilesSize, Path = x.UploadFilesPath }).ToListAsync();
            //获取反馈列表
            var FeedbackList = await dbContext.TransferFeedbacks.Where(x => x.CaseId == id).OrderBy(x => x.CreateTime).ToListAsync();
            Detail.FeedbackDetail = new List<TransferFeedbackDetailModel>();
            foreach (var a in FeedbackList) {
                TransferFeedbackDetailModel feedbackDetailInfo = new TransferFeedbackDetailModel();
                CopyToChild(a,feedbackDetailInfo);
                feedbackDetailInfo.TransferAudit = await dbContext.TransferAudits.Where(x => x.FeedbackId == a.Id).OrderByDescending(x => x.CreateTime).FirstOrDefaultAsync();
                feedbackDetailInfo.FileList= dbContext.UploadFiles.Where(x => x.UploadFilesAssociateId == a.Id).Select(x => new { Id = x.UploadFilesId, Name = x.UploadFilesName, FileType = x.UploadFilesFileType,Size=x.UploadFilesSize,Path=x.UploadFilesPath }).ToList();
                Detail.FeedbackDetail.Add(feedbackDetailInfo);
             }
            return Detail;
        }
        #endregion

        #region 获取列表
        /// <summary>
        /// 按条件分页查询数据
        /// </summary>
        /// <param name="searchModel"></param>
        /// <returns></returns>
        public async Task<object> QuestList(TransferCaseSearchModel searchModel)
        {
            var q = GetQuery(dbContext.TransferCases, searchModel);
            var qList =await q.OrderByDescending(x => x.CreateTime)
                 .PageFetch(searchModel.PageIndex, searchModel.PageSize)
                 .ToListAsync();
            var list = qList.Select(x => new
            {
                id=x.Id, //编号
                createTime=x.CreateTime,//创建时间
                createId=x.CreateId,//创建人Id
                createUser=x.CreateUser,//创建人名称
                department=x.Department,//移交部门
                problemSource=x.ProblemSource,//问题来源
                areaId=x.AreaId,//区县Id
                areaName=x.AreaName,//区县名称
                enterpriseName=x.EnterpriseName,//企业名称
                checkTime=x.CheckTime,//检查时间
                foundProblem=x.FoundProblem,//发现问题
                handlingComments=x.HandlingComments,//处理意见
                responseTime=x.ResponseTime,//答复期限
                state=x.State, //问题状态
                remind=x.ResponseTime>=(x.State>0?dbContext.TransferFeedbacks.Where(y=>y.CaseId==x.Id).Select(y=>y.CreateTime).FirstOrDefault():DateTime.Now)?0:1 //当前时间大于答复期限时，显示提醒，1显示0不显示
            });
            return new { list = list, count =await q.CountAsync() };
        }



        /// <summary>
        /// 条件过滤数据
        /// </summary>
        /// <param name="q">工作动态数据</param>
        /// <param name="searchModel">过滤条件</param>
        /// <returns></returns>
        public IQueryable<TransferCase> GetQuery(IQueryable<TransferCase> q, TransferCaseSearchModel searchModel)
        {
            //移交部门
            if (searchModel.Department.HasValue)
            {
                q = q.Where(x => x.Department== searchModel.Department);
            }
            //区县
            if (searchModel.AreaId.HasValue)
            {
                q = q.Where(x => x.AreaId == searchModel.AreaId);
            }
            //状态
            if (searchModel.State.HasValue)
            {
                q = q.Where(x => x.State == searchModel.State);
            }

            if (searchModel.UserId.HasValue)
            {
                q = q.Where(x => x.CreateId == searchModel.UserId);
            }
            if (searchModel.StartTime.HasValue)
            {
                q = q.Where(x => x.CheckTime.Date >= searchModel.StartTime.Value.Date);
            }
            if (searchModel.EndTime.HasValue)
            {
                q = q.Where(x => x.CheckTime.Date <= searchModel.EndTime.Value.Date);
            }
            return q;
        }
        #endregion

        /// <summary>
        /// 将父类的值赋值到子类中
        /// </summary>
        /// <typeparam name="TParent"></typeparam>
        /// <typeparam name="TChild"></typeparam>
        /// <param name="parent"></param>
        /// <param name="child"></param>
        public static void CopyToChild<TParent, TChild>(TParent parent, TChild child)
        {
            var ParentType = typeof(TParent);
            var Properties = ParentType.GetProperties();
            foreach (var Propertie in Properties)
            {

                //循环遍历属性
                if (Propertie.CanRead && Propertie.CanWrite)
                {
                    //进行属性拷贝
                    Propertie.SetValue(child, Propertie.GetValue(parent, null), null);
                }
            }
        }
    }
    /// <summary>
    /// 新增修改传入参数
    /// </summary>
    public class TransferCaseAddModel : TransferCase
    {
        /// <summary>
        /// 用户Id
        /// </summary>
        public Guid UserId { get; set; }
        /// <summary>
        /// 用户名
        /// </summary>
        public string UserName { get; set; }
    }

    /// <summary>
    /// 获取详情返回参数
    /// </summary>
    public class TransferCaseDetailModel : TransferCase
    {
        /// <summary>
        /// 附件列表
        /// </summary>
        public object FileList { get; set; }
        /// <summary>
        /// /反馈信息列表
        /// </summary>
        public List<TransferFeedbackDetailModel> FeedbackDetail { get; set; }       
    }
    /// <summary>
    /// 获取列表传入参数 
    /// </summary>
    public class TransferCaseSearchModel {
        /// <summary>
        /// 移交部门（0市级，1省级，2部级）
        /// </summary>
        public int? Department { get; set; }
        /// <summary>
        /// 区县Id
        /// </summary>
        public Guid? AreaId { get; set; }
        /// <summary>
        /// 任务状态（0待处理-市局下发1待审核-区县反馈2已通过-市局审核通过3已驳回-市局审核未通过）
        /// </summary>
        public int? State { get; set; }
        /// <summary>
        /// 当前用户Id
        /// </summary>
        public Guid? UserId { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }
        /// <summary>
        /// 页面索引（-1为所有）
        /// </summary>
        public int PageIndex { get; set; } = -1;
        /// <summary>
        /// 分页大小
        /// </summary>
        public int PageSize { get; set; } = 15;
    }
}
