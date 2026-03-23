using Customize_Ningbo_Service.Models.DataModels;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Customize_Ningbo_Service.Models.Tool
{
    /// <summary>
    /// 文件帮助类
    /// 2021-08-23 yu  新增
    /// </summary>
    public class FileHelper
    {
        private NingBoServeContext dbContext;
        /// <summary>
        /// 初始化数据库链接
        /// </summary>
        /// <param name="dbContext"></param>
        public FileHelper(NingBoServeContext dbContext)
        {
            this.dbContext = dbContext;
        }
        #region 文件帮助类：上传\删除文件

        /// <summary>
        /// 保存文件
        /// </summary>
        /// <param name="file">文件</param>
        /// <param name="subDirectoryn">子目录路径</param>
        /// <returns>(fullPath, fileName, ext, newFileName)</returns>
        public static async Task<Tuple<string, string, string, string,long>> SaveFile(IFormFile file,string subDirectoryn)
        {
            //if (!Directory.Exists(UploadDir))
            //{
            //    Directory.CreateDirectory(UploadDir);
            //}
            if (!Directory.Exists(UploadDir+"\\"+ subDirectoryn))
            {
                Directory.CreateDirectory(UploadDir+ "\\" + subDirectoryn);
            }
            
            var fileName = Path.GetFileNameWithoutExtension(file.FileName);
            var ext = Path.GetExtension(file.FileName).ToLower();
            var newFileName = fileName + "_" + Guid.NewGuid() + ext;
            var supportExts = new string[] //支持的文件格式
            {
                ".xlsx", ".xls", ".doc", ".docx", ".jpg", ".jpeg",  ".png", ".gif", ".mp4", ".mov", ".pdf",".txt"
            };
            if (supportExts.Contains(ext.ToLower()) == false)
            {
                return null;
            }
            var fullFile = Path.Combine(UploadDir, subDirectoryn, newFileName);
            using (var fs = new FileStream(fullFile, FileMode.Create))
            {
                await file.CopyToAsync(fs);
            }
            return Tuple.Create(fullFile, fileName, ext, fullFile.Replace(UploadDir,""), file.Length);
        }

        /// <summary>
        /// 上传目录
        /// </summary>
        public static string UploadDir
        {
            get
            {
                return Path.Combine(AppContext.BaseDirectory, "uploads");
            }
        }

        /// <summary>
        /// 删除文件
        /// </summary>
        /// <param name="path">相对路径</param>
        public static void DeleteFile(string path)
        {
            var fullPath = Path.Combine(UploadDir, path);
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }
        #endregion 

        #region 文件帮助类：上传\删除数据记录

        /// <summary>
        /// 添加上传文件记录
        /// </summary>
        /// <param name="model">信息</param>
        /// <returns></returns>
        public async Task<Guid?> AddData(UploadFiles model)
        {
            //model.UploadFilesId = Guid.NewGuid();//因为前端页面需要返回，所以放到外层
            dbContext.UploadFiles.Add(model);
            await dbContext.SaveChangesAsync();
            return model.UploadFilesId;
        }

        /// <summary>
        /// 删除文件
        /// </summary>
        /// <param name="fileId">文件编号</param>
        /// <param name="fileOpt">操作</param>
        /// <returns></returns>
        public async Task<bool> DeleteData(Guid fileId, Action<UploadFiles> fileOpt)
        {
            await dbContext.UploadFiles.TryGetById(fileId, f =>
            {
                fileOpt(f);
                dbContext.Remove(f);
            });
            await dbContext.SaveChangesAsync();
            return true;
        }

        #endregion

        #region 文件上传类

        /// <summary>
        /// 上传信息
        /// </summary>
        public class UpFileInfo
        {
            /// <summary>
            /// 上传文件
            /// </summary>
            public List<IFormFile> Files { get; set; }
            /// <summary>
            /// 文件上传子目录（必传）
            /// </summary>
            public string SubDirectory { get; set; }
            /// <summary>
            /// 关联id（必传）
            /// </summary>
            public Guid UploadFilesAssociateId { get; set; }
            /// <summary>
            /// 关联类型（必传）(0专项行动,1特别赋分,2环境问题,3典型案例,4直查案件,5环境行政处罚,6区县满意度,
            /// 7正面清单及培育企业服务值,8.加减分，9执法规范化评估值，10环境信访评估值，11曝光或挂牌督办问题数，
            /// 12案件录入情况及问题发现率,13环境安全评估值, 14自动监控查处数，15专项行动发现问题,16移交案件，17移交案件反馈，18移交反馈审核)
            /// </summary>
            public int UploadFilesAssociateType { get; set; }
            /// <summary>
            /// 上传时间（选传）
            /// </summary>
            public DateTime? UploadFilesUploadTime { get; set; }
            /// <summary>
            /// 上传文件类型（选传）（预留，文件是否需要记录所属类型）
            /// </summary>
            public string UploadFilesFileType { get; set; }
            /// <summary>
            /// 上传人员（选传）（预留，文件是否需要记录上传人员）
            /// </summary>
            public string UploadFilesUploader { get; set; }
            /// <summary>
            /// 文件类别（选传）（预留，文件是否需要分类）
            /// </summary>
            public string UploadFilesCategory { get; set; }
            /// <summary>
            /// 是否归档（选传）（默认为0，1为已归档）
            /// </summary>
            public int UploadFilesArchive { get; set; } = 0;
            /// <summary>
            /// 上一级主键id（选传）(预留)
            /// </summary>
            public Guid? UploadFilesSuperiorId { get; set; }
            /// <summary>
            /// 上级类别（选传）（预留）
            /// </summary>
            public int? UploadFilesSuperiorType { get; set; }
        }
        #endregion 
    }
}