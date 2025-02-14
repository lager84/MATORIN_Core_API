using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MATORIN_Core_API.Models.V2;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MATORIN_Core_API.Models.v2
{
    [ApiVersion("2")]
    [ApiExplorerSettings(GroupName = "v2")]
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class Change_suppreq_status_profController : Controller
    {
        private readonly TestDBContext _context;

        private readonly KvorumContext _kvorum_context;

        public Change_suppreq_status_profController(TestDBContext context , KvorumContext kvorum_context)
        {
            _context = context;

            _kvorum_context = kvorum_context;
        }

        /// <summary>
        /// Редактирование статус заявки магазин в ПРОФ.
        /// </summary>
        /// <remarks>
        /// Тестовый запрос:
        ///
        ///     POST /Change_suppreq_status
        ///     
        /// {
        /// 
        ///  "DESCRIPTION":"",
        ///  
        ///  "REQ_GUID":"c4354771-3b85-4b67-ac45-9a7fe7ea7ae1",
        ///  
        ///  "STATUS_ID":"2",
        ///  
        ///  "tokenID":"FB726D76-8BFF-4566-AF9B-103D3159787F",
        ///  
        ///  "DONE_FILES":"1.txt,2.txt"
        ///
        /// }
        /// 
        /// </remarks>
        // POST api/<controller>
        [HttpPost]
        public async Task<ActionResult<Rootobject_change_suppreq_status_prof>> Post_change_suppreq_status_prof([FromBody]Param__change_suppreq_status_prof param)
        {
            Rootobject_change_suppreq_status_prof erp = new Rootobject_change_suppreq_status_prof();

            try
            {
                if (param.DONE_FILES.Length > 0 && param.DONE_FILES.Contains("prev") && param.DONE_FILES.Contains(";"))
                {
                    string[] farr1 = param.DONE_FILES.Split("|");

                    foreach (var it in farr1)
                    {
                        string[] farr2 = it.Split(";");

                        foreach(var it1 in farr2)
                        {
                            if(it1.IndexOf("prev") == -1 && it1 != "")
                            { 
                            var user_prof_id = await _context.MOBILE_MASTER_SUPPREQ.Where(x => x.GUID == param.REQ_GUID).Select(x => x.SPECIALIST_ID).FirstOrDefaultAsync();                          
                            var Comment = await _kvorum_context.sntComment.FromSqlRaw("sntComment {0}, {1}, {2}, {3}, {4}, {5}, {6}", null , param.DESCRIPTION, null ,param.REQ_GUID, "1", it1, user_prof_id).AsNoTracking().ToListAsync();

                            }
                        }
                        

                    }

                }

                    var db = await _context.usp_QUICK_API_change_suppreq_status_prof.FromSqlRaw("usp_QUICK_API_change_suppreq_status_prof {0} , {1} , {2} , {3} , {4}", param.TokenID , param.REQ_GUID , param.STATUS_ID , param.DESCRIPTION , "").AsNoTracking().ToListAsync();

                if (db.Count == 0)
                {
                    erp = new Rootobject_change_suppreq_status_prof
                    {
                        ResultData = new Resultdata_change_suppreq_status_prof
                        {
                            Result = "Fail",
                            ErrNo = "200.2",
                            ErrMsg = "Ошибка изменения статуса заявки магазина ПРОФ",
                           
                        }
                    };

                    return erp;
                }

                if (db.Count > 0)
                {

                    Resultdata_change_suppreq_status_prof ret = new Resultdata_change_suppreq_status_prof();

                    switch (param.STATUS_ID)
                    {
                        case "1": //CANCEL
                            ret.ErrMsg = "Заявка в работе";
                            break;
                        case "2": //CLOSE
                            ret.ErrMsg = "Заявка отправлена";
                            break;
                        case "3": //RETURN
                            ret.ErrMsg = "Заявка выполнена";
                            break;
                        case "4": //RETURN
                            ret.ErrMsg = "Заявка отменена";
                            break;
                        case "5": //RETURN
                            ret.ErrMsg = "Заявка закрыта";
                            break;
                        case "6": //RETURN
                            ret.ErrMsg = "Заявка ожидает ответа Диспетчера";
                            break;
                        case "7": //RETURN
                            ret.ErrMsg = "Заявка ожидает ответа Жителя";
                            break;
                        default: //
                            ret.ErrMsg = "Статус заявки изменен";
                            break;
                    }

                    erp = new Rootobject_change_suppreq_status_prof
                    {
                        ResultData = new Resultdata_change_suppreq_status_prof
                        {
                            Result = "Success",
                            ErrNo = "0",
                            ErrMsg = ret.ErrMsg
                        }
                    };
                    return erp;
                }
                else
                {
                    erp = new Rootobject_change_suppreq_status_prof
                    {
                        ResultData = new Resultdata_change_suppreq_status_prof
                        {
                            Result = "Fail",
                            ErrNo = "700.4",
                            ErrMsg = "Изменение статуса заявки произошло с ошибкой."
                        }
                    };
                    return erp;
                }

            }
            catch (Exception e)
            {
                erp = new Rootobject_change_suppreq_status_prof
                {
                    ResultData = new Resultdata_change_suppreq_status_prof
                    {
                        Result = "Fail",
                        ErrNo = "666",
                        ErrMsg = e.Message
                    }
                };
                return erp;

            }
        }

        
    }
}
