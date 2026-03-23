using Customize_Ningbo_Service.Models.DataModels;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Customize_Ningbo_Service.DAL
{
    /// <summary>
    /// 二级问题打分记录处理
    /// </summary>
    public class ProblemScoreDal
    {

        private NingBoServeContext dbContext;
        /// <summary>
        /// 初始化数据库链接
        /// </summary>
        /// <param name="dbContext"></param>
        public ProblemScoreDal(NingBoServeContext dbContext)
        {
            this.dbContext = dbContext;
        }
        /// <summary>
        /// 添加修改二级问题打分数据
        /// </summary>
        /// <param name="score">单条打分记录</param>
        /// <returns>
        /// {true/错误信息
        /// </returns>
        public async Task<object> AddOrUpdateProblemScore(ProblemScore score)
        {
            try
            {
                //需要测试验证
                using (var db = new NingBoServeContext())
                {
                    var rowState = "upd";
                    ProblemScore i = null;
                    i = (from u in db.ProblemScores
                         where u.ProblemScoreId == score.ProblemScoreId
                         select u).FirstOrDefault();
                    if (i == null)
                    {
                        i = new ProblemScore();
                        i.ProblemScoreCreateTime = DateTime.Now;//创建时间
                        rowState = "add";
                    }
                    else
                    {
                        i.ProblemScoreUpdateTime = DateTime.Now;//更新时间
                    }

                    i.ProblemScoreId = score.ProblemScoreId;//问题打分记录id
                    i.ProblemScoreUserType = score.ProblemScoreUserType;//对应打分用户类型（0:主办人1: 副办人） 
                    i.ProblemScoreUserId = score.ProblemScoreUserId;//关联用户id
                    i.ProblemScoreUserOldName = score.ProblemScoreUserOldName;//任务创建时，关联组别名称（新增）
                    i.ProblemScoreReal = score.ProblemScoreReal;//问题实际得分
                    i.ProblemScoreProblemId = score.ProblemScoreProblemId;//问题记录id
                    if (rowState == "add") db.ProblemScores.Add(i);
                    await db.SaveChangesAsync();
                    return true;
                }
            }
            catch (Exception ex)
            {
                return new { msg = ex.Message, start = false, info = score };
            }
      
        }


        /// <summary>
        /// 删除行动记录关联带队领导
        /// </summary>
        /// <param name="problemId">行动记录id</param>
        /// <returns>
        /// {true/错误信息
        /// </returns>
        public async Task<object> DeleteActionLeadersByProblemId(Guid problemId)
        {
            try
            {
                using (var db = new NingBoServeContext())
                {
                    var List = db.ProblemScores.Where(l => l.ProblemScoreProblemId == problemId).ToList();
                    if (List.Count()>0)
                    {
                        db.ProblemScores.RemoveRange(List);
                    }
                    await db.SaveChangesAsync();
                    return true;
                }
            }
            catch (Exception ex)
            {
                return new { msg = ex.Message, start = false, info = problemId };
            }
        }

        /// <summary>
        /// 获取打分数据清单
        /// </summary>
        /// <param name="json"></param>
        /// <param name="problemIds"></param>
        /// <returns></returns>
        public List<ProblemScore> GetProblemScoreData(JObject json,List<Guid> problemIds)
        {
            //主体为专项行动打分记录，关联专项行动信息，先按组别分组，再按处室分组
            dynamic js = json;
            Guid? officeId = js.officeId;//处室id
            Guid? userId = js.userId;//用户id
            string userNameKey = js.userNameKey;//用户关键字查查询
            using (var db = new NingBoServeContext())
            {
                //用户数据列表
                var scoreDataList = db.ProblemScores.Where(s => problemIds.Contains(s.ProblemScoreProblemId)).ToList();
                //数据过滤
                if (officeId.HasValue)
                {
                    //从处室id反算用户列表
                    var userIds = db.Users.Where(u => u.UserOffice == officeId).ToList().Select(u=>u.UserId).ToList();
                    scoreDataList = scoreDataList.Where(s => userIds.Contains(s.ProblemScoreUserId)).ToList();
                }
                if (userId.HasValue)
                {
                    scoreDataList = scoreDataList.Where(s => s.ProblemScoreUserId == userId).ToList();
                }
                if (!string.IsNullOrEmpty(userNameKey))
                {
                    scoreDataList = scoreDataList.Where(s => string.IsNullOrEmpty(s.ProblemScoreUserOldName) && s.ProblemScoreUserOldName.Contains(userNameKey)).ToList();
                }
                return scoreDataList;
            }
        }


    }
}
