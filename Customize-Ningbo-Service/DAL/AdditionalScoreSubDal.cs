using Customize_Ningbo_Service.Models.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Customize_Ningbo_Service.DAL
{
    /// <summary>
    /// 赋分副办信息处理类
    /// </summary>
    public class AdditionalScoreSubDal
    {
        private NingBoServeContext dbContext;
        /// <summary>
        /// 初始化数据库链接
        /// </summary>
        /// <param name="dbContext"></param>
        public AdditionalScoreSubDal(NingBoServeContext dbContext)
        {
            this.dbContext = dbContext;
        }

        /// <summary>
        /// 添加修改赋分副办打分信息
        /// </summary>
        /// <param name="subInfo">单条副办打分记录</param>
        /// <returns>
        /// {true/错误信息
        /// </returns>
        public async Task<object> AddOrUpdateAdditionalScoreSub(AdditionalScoreSub subInfo)
        {
            try
            {
                //需要测试验证
                using (var db = new NingBoServeContext())
                {
                    var rowState = "upd";
                    AdditionalScoreSub i = null;
                    i = (from u in db.AdditionalScoreSubs
                         where u.AdditionalScoreSubId == subInfo.AdditionalScoreSubId
                         select u).FirstOrDefault();
                    if (i == null)
                    {
                        i = new AdditionalScoreSub();
                        i.AdditionalScoreSubCreateTime = DateTime.Now;//创建时间
                        rowState = "add";
                    }
                    else
                    {
                        i.AdditionalScoreSubUpdateTime = DateTime.Now;//更新时间
                    }

                    i.AdditionalScoreSubId = subInfo.AdditionalScoreSubId;//赋分子表记录id
                    i.AdditionalScoreSubMainType = subInfo.AdditionalScoreSubMainType;//赋分类型（1:特别赋分3: 典型案例4: 直查案件）
                    i.AdditionalScoreSubMainId = subInfo.AdditionalScoreSubMainId;//赋分记录id
                    i.AdditionalScoreSubUserType = subInfo.AdditionalScoreSubUserType;//对应打分用户类型（0:主办人1: 副办人）
                    i.AdditionalScoreSubUserId = subInfo.AdditionalScoreSubUserId;//关联用户id
                    i.AdditionalScoreSubUserName = subInfo.AdditionalScoreSubUserName;//任务创建时，用户名称
                    i.AdditionalScoreSubOfficeId = subInfo.AdditionalScoreSubOfficeId;//赋分人员对应处室id
                    i.AdditionalScoreSubOfficeName = subInfo.AdditionalScoreSubOfficeName;//赋分人员对应处室名称
                    i.AdditionalScoreSubReal = subInfo.AdditionalScoreSubReal;//问题实际得分

                    if (rowState == "add") db.AdditionalScoreSubs.Add(i);
                    await db.SaveChangesAsync();
                    return true;
                }
            }
            catch (Exception ex)
            {
                return new { msg = ex.Message, start = false, info = subInfo };
            }

        }


        /// <summary>
        /// 删除赋分下所有关联的副办记录
        /// </summary>
        /// <param name="mainId">赋分id</param>
        /// <returns>
        /// {true/错误信息}
        /// </returns>
        public async Task<object> DeleteAdditionalScoreSubByMainId(Guid mainId)
        {
            try
            {
                using (var db = new NingBoServeContext())
                {
                    var List = db.AdditionalScoreSubs.Where(l => l.AdditionalScoreSubMainId == mainId).ToList();
                    if (List.Count() > 0)
                    {
                        db.AdditionalScoreSubs.RemoveRange(List);
                    }
                    await db.SaveChangesAsync();
                    return true;
                }
            }
            catch (Exception ex)
            {
                return new { msg = ex.Message, start = false, info = mainId };
            }
        }


    }
}
