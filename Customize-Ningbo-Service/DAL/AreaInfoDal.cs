using Customize_Ningbo_Service.Models.DataModels;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Customize_Ningbo_Service.DAL
{
    /// <summary>
    /// 区域基础信息操作类.
    /// </summary>
    public class AreaInfoDal
    {
        private NingBoServeContext dbContext;
        /// <summary>
        /// 初始化数据库链接
        /// </summary>
        /// <param name="dbContext"></param>
        public AreaInfoDal(NingBoServeContext dbContext)
        {
            this.dbContext = dbContext;
        }
        /// <summary>
        /// 区域信息
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public async Task<object> AddOrUpdateAreaInfo(JObject json)
        {
            try
            {
                dynamic js = json;
                //数据处理状态，add/upd
                string rstate = js.rowState;
                Guid id = js.id;
                //新增部门
                using (var db = new NingBoServeContext())
                {
                    AreaInfo i = null;

                    if (rstate == "add")
                    {
                        i = new AreaInfo();
                        i.AreaInfoCreateTime = DateTime.Now;//创建时间
                        i.AreaInfoCreateId = js.userId;//修改人id
                        i.AreaInfoCreateUser = js.userName;//修改人id
                    }
                    else
                    {
                        i = await (from o in db.AreaInfos
                                   where o.AreaInfoId == id
                                   select o).FirstOrDefaultAsync();
                        //当修改时，新增修改记录日志,日志不存在更新
                        AreaChangeLog ch = new AreaChangeLog();
                        ch.AreaChangeLogId = Guid.NewGuid();//区域核定人数变更记录id
                        ch.AreaChangeLogAreaId = id;//关联区域id

                        ch.AreaChangeLogOldName = i.AreaInfoName;//旧区域名称记录
                        ch.AreaChangeLogNewName = js.name;//新区域名称记录

                        ch.AreaChangeLogOldPeople = i.AreaInfoPeople;//旧区域核定人数记录
                        ch.AreaChangeLogNewPeople = js.people;//新区域核定人数记录

                        ch.AreaChangeLogOldContact = i.AreaInfoContact;//旧区域联系人记录
                        ch.AreaChangeLogNewContact = js.contact;//新区域联系人记录

                        ch.AreaChangeLogOldTelephone = i.AreaInfoTelephone;//旧区域联系电话记录
                        ch.AreaChangeLogNewTelephone = js.telephone;//新区域联系电话记录

                        ch.AreaChangeLogOldContactId = i.AreaInfoContactId;//旧区域联系人id记录
                        ch.AreaChangeLogNewContactId = js.contactId;//新区域联系人id记录

                        ch.AreaChangeLogCreateTime = DateTime.Now;//创建时间，修改日志创建时间
                        ch.AreaChangeLogOldTime = i.AreaInfoCreateTime;//数据历史记录时间，该记录最早生成时间
                        ch.AreaChangeLogNewTime = i.AreaInfoUpdateTime;//数据调整时间 数据上一次一次调整时间
                                                                        
                        ch.AreaChangeLogTime = DateTime.Now;//数据记录调整时间记录,当前修改时间
                        ch.AreaChangeLogUserId = js.userId;//创建人id,修改用户id
                        ch.AreaChangeLogUserName = js.userName;//创建人,修改用户姓名
                        i.AreaInfoUpdateTime = DateTime.Now;//修改时间
                        i.AreaInfoUpdateId = js.userId;//修改人id
                        i.AreaInfoUpdateUser = js.userName;//修改人id
                        db.AreaChangeLogs.Add(ch);
                    }
                    i.AreaInfoId = id;
                    i.AreaInfoName = js.name;//区域名称，一般不会变动
                    i.AreaInfoPeople = js.people;//区域核定人数
                    i.AreaInfoContact = js.contact;//区域联系人
                    i.AreaInfoTelephone = js.telephone;//区域联系电话
                    i.AreaInfoContactId = js.contactId;//区域联系人id 

                    if (rstate == "add") db.AreaInfos.Add(i);

                    await db.SaveChangesAsync();
                    return true;
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        /// <summary>
        /// 获取区域列表，同时把核定人数带出来，以便于核定编制数列表页，通用展示
        /// </summary>
        /// <returns></returns>
        public async Task<object> GetListForArea (JObject json)
        {
            try
            {
                dynamic js = json;
                //区域关键字
                string areaKey = js.areaKey;
                Guid? id = js.id;
                using (var db = new NingBoServeContext())
                {
                    var areaList =await (from a in db.AreaInfos
                             select new
                             {
                                 name = a.AreaInfoName,
                                 id = a.AreaInfoId,
                                 people = a.AreaInfoPeople
                             }).ToListAsync();

                    if (!string.IsNullOrEmpty(areaKey))
                    {
                        areaList = areaList.Where(x => x.name.Contains(areaKey)).ToList();
                    }
                    if (id.HasValue)
                    {
                        areaList = areaList.Where(x => x.id==id).ToList();
                    }
                    return areaList.Distinct().ToList();
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        /// <summary>
        /// 根据区域id获取区域详情
        /// </summary>
        /// <param name="json"></param>
        /// <returns></returns>
        public async Task<object> GetAreaInfoById(JObject json) 
        {
            try
            {
                dynamic js = json;
                Guid id = js.id;
                //新增部门
                using (var db = new NingBoServeContext()) 
                {
                    var info = await (from a in db.AreaInfos
                                      where a.AreaInfoId == id
                                      select new
                                      {
                                          id= a.AreaInfoId,
                                          name= a.AreaInfoName,
                                          people = a.AreaInfoPeople,
                                          telephone= a.AreaInfoTelephone,
                                          contact=a.AreaInfoContact,
                                          contactId=a.AreaInfoContactId
                                      }
                                     ).FirstOrDefaultAsync();
                    return info;
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        //为了导入方便增加

        /// <summary>
        /// 根据区域名查询区域id
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public async Task<Guid?> GetAreaIdByName(string name)
        {
            try
            {
                using (var db = new NingBoServeContext())
                {
                    var info = await (from a in db.AreaInfos
                                      where a.AreaInfoName == name
                                      select new
                                      {
                                          id = a.AreaInfoId,
                                      }
                                     ).FirstOrDefaultAsync();
                    return info.id;
                }
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        //目前区县没有删除功能
    }
}
