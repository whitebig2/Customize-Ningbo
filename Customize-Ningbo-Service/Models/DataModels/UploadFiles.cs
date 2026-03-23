using Microsoft.AspNetCore.Http;
using System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Customize_Ningbo_Service.Models.DataModels
{
    /// <summary>
    /// 关联文件表  文件类型 0专项行动,1特别赋分,2环境问题,3典型案例,4直查案件,5环境行政处罚,6区县满意度,7正面清单及培育企业服务值,
    /// 8.加减分，9执法规范化评估值,10环境信访评估值，11曝光或挂牌督办问题数，12案件录入情况及问题发现率,13环境安全评估值,
    /// 14自动监控查处数，15专项行动发现问题，16移交案件，17移交案件反馈，18移交反馈审核
    ///  2022-02-14
    /// </summary>
    public partial class UploadFiles
    {
        /// <summary>
        /// 关联id（必传）
        /// </summary>
        public Guid UploadFilesAssociateId { get; set; }
        /// <summary>
        /// 关联类型（必传）(0专项行动,1特别赋分,2环境问题,3典型案例,4直查案件,5环境行政处罚,6区县满意度,7正面清单及培育企业服务值,
        /// 8.加减分，9执法规范化评估值，10环境信访评估值，11曝光或挂牌督办问题数，12案件录入情况及问题发现率,13环境安全评估值,
        /// 14自动监控查处数，15专项行动发现问题,16移交案件，17移交案件反馈，18移交反馈审核)
        /// </summary>
        public int UploadFilesAssociateType { get; set; }
        /// <summary>
        /// 编号
        /// </summary>
        public Guid UploadFilesId { get; set; }
        /// <summary>
        /// 文件名
        /// </summary>
        public string UploadFilesName { get; set; }
        /// <summary>
        /// 路径
        /// </summary>
        public string UploadFilesPath { get; set; }
        /// <summary>
        /// 上传时间
        /// </summary>
        public DateTime? UploadFilesUploadTime { get; set; }
        /// <summary>
        /// 上传文件类型（预留，文件是否需要记录所属类型）
        /// </summary>
        public string UploadFilesFileType { get; set; }
        /// <summary>
        /// 上传人员（预留，文件是否需要记录上传人员）
        /// </summary>
        public string UploadFilesUploader { get; set; }
        /// <summary>
        /// 文件类别（预留，文件是否需要分类）
        /// </summary>
        public string UploadFilesCategory { get; set; }
        /// <summary>
        /// 是否归档（默认为0，1为已归档）
        /// </summary>
        public int UploadFilesArchive { get; set; } = 0;
        /// <summary>
        /// 上一级主键id
        /// </summary>
        public Guid? UploadFilesSuperiorId { get; set; }
        /// <summary>
        /// 关联类型(0专项行动,1特别赋分,2环境问题,3典型案例,4直查案件,5环境行政处罚)
        /// </summary>
        public int? UploadFilesSuperiorType { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime UploadFilesCreateTime { get; set; }
        /// <summary>
        /// 最后修改时间
        /// </summary>
        public DateTime? UploadFilesUpdateTime { get; set; }
        /// <summary>
        /// 文件大小
        /// </summary>
        public int? UploadFilesSize { get; set; }

    }
}