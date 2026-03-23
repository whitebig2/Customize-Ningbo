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
    public class SpecialLibraryDal
    {
        private NingBoServeContext dbContext;
        /// <summary>
        /// 初始化数据库链接
        /// </summary>
        /// <param name="dbContext"></param>
        public SpecialLibraryDal(NingBoServeContext dbContext)
        {
            this.dbContext = dbContext;
        }

        #region 新增

        /// <summary>
        /// 新增问题
        /// </summary>
        /// <param name="model">整改数据</param>
        /// <returns></returns>
        public async Task<object> Add(SpecialLibraryAddModel model)
        {
            //主表新增
            SpecialLibrary SpecialLibraryInfo = new SpecialLibrary();
            SpecialLibraryInfo = model;
            SpecialLibraryInfo.CreateTime = DateTime.Now;
            SpecialLibraryInfo.CreateId = model.UserId;
            SpecialLibraryInfo.CreateName = model.UserName;
            dbContext.SpecialLibrarys.Add(SpecialLibraryInfo);           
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
        public async Task<object> Update(SpecialLibraryAddModel model)
        {

                //主表修改
                var obj = await dbContext.SpecialLibrarys.FindAsync(model.Id);
                if (obj == null)
                {
                    return new { State = false, Msg = "修改失败，未找到该条记录", guid = model.Id };
                }
                obj.Name = model.Name;
                obj.StartTime = model.StartTime;
                obj.EndTime = model.EndTime;
                obj.Type = model.Type;
                obj.Detail = model.Detail;
                obj.UpdateTime = DateTime.Now;
                obj.UpdateId = model.UserId;
                obj.UpdateName = model.UserName;

            await dbContext.SaveChangesAsync();
            return new { State = true, Msg = "修改成功",Id= model.Id };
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
                await dbContext.SpecialLibrarys.DeleteById(id);           
                await dbContext.SaveChangesAsync();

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
            SpecialLibraryDetailModel Detail = new SpecialLibraryDetailModel();
            var Info = await dbContext.SpecialLibrarys.FindAsync(id);
            //将父级数据赋值给子级
            CopyToChild(Info, Detail);                  

            return Detail;
        }
        #endregion

        #region 获取列表
        /// <summary>
        /// 按条件分页查询数据
        /// </summary>
        /// <param name="searchModel"></param>
        /// <returns></returns>
        public async Task<object> QuestList(SpecialLibrarySearchModel searchModel)
        {
            var q = GetQuery(dbContext.SpecialLibrarys, searchModel);
            var qList = await q.OrderByDescending(x => x.CreateTime)
                 .PageFetch(searchModel.PageIndex, searchModel.PageSize).Select(x => new
                 {
                     Id = x.Id, //编号
                     CreateTime = x.CreateTime,//创建时间
                     CreateId = x.CreateId,//创建人Id
                     CreateUser = x.CreateName,//创建人名称
                     Name = x.Name,//名称
                     StartTime = x.StartTime,//开始时间
                     EndTime = x.EndTime,//结束时间
                     Type = x.Type,//类别（0市级，1省级，2部级）
                     Detail = x.Detail //详情
                 }).ToListAsync();         
            return new { list = qList, count = q.Count() };
        }



        /// <summary>
        /// 条件过滤数据
        /// </summary>
        /// <param name="q">工作动态数据</param>
        /// <param name="searchModel">过滤条件</param>
        /// <returns></returns>
        public IQueryable<SpecialLibrary> GetQuery(IQueryable<SpecialLibrary> q, SpecialLibrarySearchModel searchModel)
        {
            //类别
            if (searchModel.Type.HasValue)
            {
                q = q.Where(x => x.Type== searchModel.Type);
            }
            //关键字查询
            if (!string.IsNullOrEmpty(searchModel.Key))
            {
                q = q.Where(x => x.Name.Contains(searchModel.Key));
            }

            if (searchModel.UserId.HasValue)
            {
                q = q.Where(x => x.CreateId == searchModel.UserId);
            }
            if (searchModel.StartTime.HasValue)
            {
                q = q.Where(x => x.StartTime.Date >= searchModel.StartTime.Value.Date);
            }
            if (searchModel.EndTime.HasValue)
            {
                q = q.Where(x => x.EndTime.Date <= searchModel.EndTime.Value.Date);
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
    public class SpecialLibraryAddModel : SpecialLibrary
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
    public class SpecialLibraryDetailModel : SpecialLibrary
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
    public class SpecialLibrarySearchModel {
        /// <summary>
        /// 类别（0市级，1省级，2部级）
        /// </summary>
        public int? Type { get; set; }

        /// <summary>
        ///关键字查询
        /// </summary>
        public string Key { get; set; }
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
