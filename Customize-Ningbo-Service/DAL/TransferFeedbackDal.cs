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
    public class TransferFeedbackDal
    {
        private NingBoServeContext dbContext;
        /// <summary>
        /// 初始化数据库链接
        /// </summary>
        /// <param name="dbContext"></param>
        public TransferFeedbackDal(NingBoServeContext dbContext) 
        {
            this.dbContext = dbContext;
        }

        #region 新增

        /// <summary>
        /// 新增问题
        /// </summary>
        /// <param name="model">整改数据</param>
        /// <returns></returns>
        public async Task<object> Add(TransferFeedbackAddModel model)
        {
            try
            {
                //主表新增
                TransferFeedback TransferFeedbackInfo = new TransferFeedback();
                TransferFeedbackInfo = model;
                TransferFeedbackInfo.CreateTime = DateTime.Now;
                TransferFeedbackInfo.CreateId = model.UserId;
                TransferFeedbackInfo.CreateUser = model.UserName;
                dbContext.TransferFeedbacks.Add(TransferFeedbackInfo);

                ////将移交问题状态改为带审核
                var CaseInfo = await dbContext.TransferCases.FindAsync(model.CaseId);
                CaseInfo.State = 1;
                if (CaseInfo.HandlingComments == 1)
                {//案件
                    if (model.IspPunish != 0)
                    {
                        CaseInfo.Deduction = CaseInfo.Deduction ?? 0 - 1;
                    }
                }
                else
                {//问题
                    if (CaseInfo.ResponseTime < DateTime.Now)
                    {
                        //未按期反馈
                        CaseInfo.Deduction = CaseInfo.Deduction ?? 0 - 0.5M;
                    }

                }
                await dbContext.SaveChangesAsync();

                return new { State = true, Msg = "新增成功", guid = model.Id };
            }
            catch (Exception ex) {
                return ex;
            }
        }
        #endregion 新增

        #region 修改
        /// <summary>
        /// 修改问题信息
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<object> Update(TransferFeedbackAddModel model)
        {
            //主表修改
            var obj = await dbContext.TransferFeedbacks.FindAsync(model.Id);
            if (obj == null)
            {
                return new { State = false, Msg = "修改失败，未找到该条记录", guid = model.Id };
            }
            //obj = model;
            obj.Assistant = model.Assistant;
            obj.IspPunish = model.IspPunish;
            obj.IsRectification = model.IsRectification;
            obj.Organiser = model.Organiser;
            obj.PunishAmount = model.PunishAmount;
            obj.PunishReason = model.PunishReason;
            obj.RectificationReason = model.RectificationReason;
            obj.SuperiorType = model.SuperiorType;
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
                await dbContext.TransferFeedbacks.DeleteById(id);           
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
            TransferFeedbackDetailModel Detail = new TransferFeedbackDetailModel();
            var Info = await dbContext.TransferFeedbacks.FindAsync(id);
            //将父级数据赋值给子级
            CopyToChild(Info, Detail);
            Detail.FileList = dbContext.UploadFiles.Where(x => x.UploadFilesAssociateId == id).Select(x => new { Id=x.UploadFilesId, Name=x.UploadFilesName, FileType=x.UploadFilesFileType }).ToList();//附件列表           
            return Detail;
        }
        #endregion

        #region 审核
        /// <summary>
        /// 审核接口
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public async Task<object> Audit(AuditModel model) {
            var FeedBackInfo = await dbContext.TransferFeedbacks.Where(x => x.Id == model.Id).FirstOrDefaultAsync();
            var caseInfo = await dbContext.TransferCases.FindAsync(FeedBackInfo.CaseId);
            if (model.State == 1)
            {//通过
                caseInfo.State = 2;
            }
            else {
                //驳回
                caseInfo.State = 3;
            }
            //得分计算
            if (caseInfo.HandlingComments == 1)
            {//案件
                if (model.State == 1)
                {
                    if (FeedBackInfo.IspPunish == 1)
                    {//整改到位

                        caseInfo.Deduction = caseInfo.Deduction ?? 0 + 0.5M;

                    }
                    else if (FeedBackInfo.IspPunish == 2) {
                        caseInfo.Deduction = caseInfo.Deduction ?? 0 + 1;
                    }
                }
            }
            else
            {//问题

                if (model.State == 0)
                {//被驳回扣0.5分
                    caseInfo.Deduction = caseInfo.Deduction ?? 0 - 0.5M;
                }

            }
            //新增审核日志
            TransferAudit transferAudit = new TransferAudit();
            transferAudit.Id = Guid.NewGuid();
            transferAudit.Auditor = model.Auditor;
            transferAudit.AuditorId = model.AuditorId;
            transferAudit.Department = model.Department;
            transferAudit.DepartmentId = model.DepartmentId;
            transferAudit.FeedbackId = model.Id;
            transferAudit.Reason = model.Reason;
            transferAudit.State = model.State;
            transferAudit.CreateId = model.UserId;
            transferAudit.CreateUser = model.UserName;
            transferAudit.CreateTime = DateTime.Now;
            dbContext.TransferAudits.Add(transferAudit);
            await dbContext.SaveChangesAsync();
            return true;
        }
        /// <summary>
        /// 审核日志
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<List<TransferAudit>> AuditLog(Guid id) {
            var AuditLogList = await dbContext.TransferAudits.Where(x => x.FeedbackId == id).OrderByDescending(x=>x.CreateTime).ToListAsync();
            return AuditLogList;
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
    public class TransferFeedbackAddModel : TransferFeedback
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
    public class TransferFeedbackDetailModel : TransferFeedback
    {
        /// <summary>
        /// 审核信息
        /// </summary>
        public TransferAudit TransferAudit { get; set; }
        /// <summary>
        /// 附件列表
        /// </summary>
        public object FileList { get; set; }
        ///// <summary>
        ///// 创建人Id
        ///// </summary>
        //public Guid? createId { get => CreateId; }
        ///// <summary>
        ///// 创建人名称
        ///// </summary>
        //public string createUser { get => CreateUser; }
        ///// <summary>
        ///// 创建时间
        ///// </summary>
        //public DateTime? createTime { get => CreateTime; }
        ///// <summary>
        ///// 更新人Id
        ///// </summary>
        //public Guid? updateId { get => UpdateId; }
        ///// <summary>
        ///// 更新人
        ///// </summary>
        //public string updateUser { get => UpdateUser; }
        ///// <summary>
        ///// 更新时间
        ///// </summary>
        //public DateTime? updateTime { get => UpdateTime; }
    }
    /// <summary>
    /// 获取列表传入参数 
    /// </summary>
    public class TransferFeedbackSearchModel {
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
    /// <summary>
    /// 审核传入参数
    /// </summary>
    public class AuditModel {
        /// <summary>
        /// 审核模块Id
        /// </summary>
        public Guid Id { get; set; }
        /// <summary>
        /// 审核详情
        /// </summary>
        public string Reason { get; set; }
        /// <summary>
        /// 审核状态(1通过0驳回)
        /// </summary>
        public int State { get; set; }
        /// <summary>
        /// 审核人
        /// </summary>
        public string Auditor { get; set; }
        /// <summary>
        /// 审核人id
        /// </summary>
        public Guid? AuditorId { get; set; }
        /// <summary>
        /// 审核部门
        /// </summary>
        public string Department { get; set; }
        /// <summary>
        /// 审核部门id
        /// </summary>
        public Guid? DepartmentId { get; set; }
        /// <summary>
        /// 当前登入用户Id
        /// </summary>
        public Guid UserId { get; set; }
        /// <summary>
        /// 当前登入用户名称
        /// </summary>
        public string UserName { get; set; }
    }
}
