using Customize_Ningbo_Service.Models.DataModels;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using ustomize_Ningbo_Service.ApiControllers;
using static Customize_Ningbo_Service.Models.Tool.FileHelper;

namespace Customize_Ningbo_Service.ApiControllers
{
    /// <summary>
    /// 文件处理类
    /// </summary>
    public class FileController : ApiController
    {
        private readonly IWebHostEnvironment hostingEnvironment;
        Models.Tool.FileHelper fileHelper;
        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="environment"></param>
        /// <param name="dbContext"></param>
        public FileController(IWebHostEnvironment environment, NingBoServeContext dbContext)
        {
            hostingEnvironment = environment;
            fileHelper = new Models.Tool.FileHelper(dbContext);
        }

        /// <summary>
        /// 添加文件
        /// </summary>
        /// <param name="info">上传信息</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<List<UploadFiles>> AddFile([FromForm] UpFileInfo info)
        {
            List<UploadFiles> modelList = new List<UploadFiles>();
            //便利
            foreach (var file in info.Files)
            {
                var fTup = await Models.Tool.FileHelper.SaveFile(file, info.SubDirectory);

                if (fTup == null)
                {
                    return null;
                }
                (string fullPath, string fileName, string ext, string newFileName,long size) = fTup;
                var model = new UploadFiles
                {
                    UploadFilesId = Guid.NewGuid(),
                    UploadFilesName = fileName + ext,
                    UploadFilesPath = newFileName,
                    UploadFilesArchive = info.UploadFilesArchive,
                    UploadFilesAssociateId = info.UploadFilesAssociateId,
                    UploadFilesAssociateType = info.UploadFilesAssociateType,
                    UploadFilesCategory = info.UploadFilesCategory,
                    UploadFilesCreateTime = DateTime.Now,
                    UploadFilesFileType = info.UploadFilesFileType,
                    UploadFilesUpdateTime = DateTime.Now,
                    UploadFilesSuperiorId = info.UploadFilesSuperiorId,
                    UploadFilesSuperiorType = info.UploadFilesSuperiorType,
                    UploadFilesUploader = info.UploadFilesUploader,
                    UploadFilesUploadTime = info.UploadFilesUploadTime.HasValue ? info.UploadFilesUploadTime : DateTime.Now,
                    UploadFilesSize =int.Parse(size.ToString())
                };
                await fileHelper.AddData(model);
                modelList.Add(model);
            }
            return modelList;
        }

        /// <summary>
        /// 删除文件
        /// </summary>
        /// <param name="fileId">文件编号</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<bool> DeleteFile(Guid fileId)
        {
            return await fileHelper.DeleteData(fileId, f =>
            {
                Models.Tool.FileHelper.DeleteFile(f.UploadFilesPath);
            });
        }

        /// <summary>
        /// 获取文件
        /// </summary>
        /// <param name="path">文件路径</param>
        /// <returns>返回图片数据流</returns>
        [HttpGet]
        public IActionResult GetFile(string path)
        {
            var dirPath = Models.Tool.FileHelper.UploadDir;
            var fileName = path.Split('\\')[path.Split('\\').Length - 1];
            var subDir = path.Replace(fileName, "");
            
            var fullPath = Path.Combine(dirPath+ subDir, fileName);
            //using (StreamWriter sw = new StreamWriter(@"C:\BlackYuTestWeb\n宁波市局智管服\uploads\special\names.txt"))
            //{
            //        sw.WriteLine(fullPath);
            //    sw.WriteLine(dirPath);
            //    sw.WriteLine(path);
            //}
            //var fileName = path.Split('\\')[path.Split('\\').Length - 1];
            if (System.IO.File.Exists(fullPath))
            {
                var stream = new FileStream(fullPath, FileMode.Open, FileAccess.Read);

                stream.Position = 0;
                HttpResponseMessage response = new HttpResponseMessage();
                response.StatusCode = HttpStatusCode.OK;
                response.Content = new StreamContent(stream);

                var ext = Path.GetExtension(path).ToLower();
                var extDic = new Dictionary<string, string>
                {
                    {".jpg", "image/jpeg" },
                    {".png", "image/png" },
                    {".mp4", "video/mp4" },
                    {".pdf", "application/pdf" },
                };
                if (extDic.ContainsKey(ext))
                {
                    response.Content.Headers.ContentType = new MediaTypeHeaderValue(extDic[ext]);
                    return File(stream, extDic[ext]);
                }
                else
                {
                    return File(stream, "application/octet-stream", Path.GetFileName(path));
                }
            }
            else
            {
                return NotFound();
            }
        }
    }
}
