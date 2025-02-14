using MATORIN_Core_API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MATORIN_Core_API.Controllers.Prof_request_edit.V2
{
    [ApiVersion("2")]
    [ApiExplorerSettings(GroupName = "v2")]
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class Prof_request_editController : Controller
    {
        private readonly TestDBContext _context;

        public Prof_request_editController(TestDBContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Редактирование заявки.
        /// </summary>
        /// <remarks>
        /// Тестовый запрос:
        ///
        ///     POST /Prof_request_edit
        ///     
        /// {"profRequest":
        /// 
        /// {"DATE":"2020-03-23",
        /// 
        /// "ENTRANCE":"0",
        /// 
        /// "FILES":"",
        /// 
        /// "FLOOR":"0",
        /// 
        /// "ID":"10324",
        /// 
        /// "MOBILE_NUMBER":"10324",
        /// 
        /// "OBJECT_GUID":"708FE989-71B1-FAB7-4325-7F18004498EB",
        /// 
        /// "PHONE":"2",
        /// 
        /// "REQUEST_TEXT":"тестик",
        /// 
        /// "ROOM_NUMBER":"",
        /// 
        /// "ROOM_TYPE":"1",
        /// 
        /// "SERVICES":[],
        /// 
        /// "STATUS_ID":"1",
        /// 
        /// "TIME":"22:14:06",
        /// 
        /// "TOKEN_ID":"76A093B4-30B6-4C22-8193-637BA406C73C",
        /// 
        /// "TOTAL_COST":"0.0",
        ///  
        /// "PROF_DATE_TOWORK":"2020-03-23" , //Не обязательные
        /// 
        /// "PROF_TIME_TOWORK":"22:14:06", //Не обязательные
        /// 
        /// "PROF_END_DATE":"2020-03-23" , //Не обязательные
        /// 
        /// "PROF_END_TIME" :"22:14:06", //Не обязательные
        /// 
        /// }}
        /// 
        /// </remarks>
        // POST api/<controller>
        [HttpPost]
        public async Task<ActionResult<Rootobject_edit_request_prof>> Post_edit_request_prof([FromBody]ProfRequest param)
        {
            Rootobject_edit_request_prof erp = new Rootobject_edit_request_prof();
            List<usp_QUICK_API_edit_request_prof_Result> lerp = new List<usp_QUICK_API_edit_request_prof_Result>();
            int scount = 0;

            try
            {
                var db = await _context.usp_QUICK_API_edit_request_prof_Result.FromSqlRaw("usp_QUICK_API_edit_request_prof {0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},{19},{20}",
                param.profRequest.LOAD_GUID, param.profRequest.ID, param.profRequest.STATUS_ID, param.profRequest.DATE, param.profRequest.TIME, param.profRequest.REQUEST_NUMBER, param.profRequest.TOTAL_COST, param.profRequest.TOKEN_ID, param.profRequest.OBJECT_GUID, param.profRequest.ENTRANCE, param.profRequest.FLOOR, param.profRequest.ROOM_TYPE,
                 param.profRequest.ROOM_NUMBER, param.profRequest.REQUEST_TEXT, param.profRequest.FILES, param.profRequest.DESC_FILES_STATUS, param.profRequest.DESC_TEXT_STATUS , param.profRequest.PROF_DATE_TOWORK, param.profRequest.PROF_TIME_TOWORK, param.profRequest.PROF_END_DATE, param.profRequest.PROF_END_TIME).AsNoTracking().ToListAsync();

                if (db.Count == 0)
                {
                    erp = new Rootobject_edit_request_prof
                    {
                        ResultData = new Resultdata_edit_request_prof
                        {
                            Result = "Fail",
                            ErrNo = "200.2",
                            ErrMsg = "Ошибка отправки заявки ПРОФ",
                            ID = "-1",
                            COUNT = "0",
                        }
                    };
                    return erp;
                }

                foreach (var i in db)
                {
                    lerp.Add(new usp_QUICK_API_edit_request_prof_Result
                    {
                        ID = i.ID
                    });

                    if (param.profRequest.SERVICES.Count() > 0)
                    {
                        foreach (var s in param.profRequest.SERVICES)
                        {
                            var sdb = await _context.Database.ExecuteSqlRawAsync("usp_QUICK_API_add_service_prof {0},{1},{2},{3},{4}", param.profRequest.ID, s.P_SERVICE_ID, s.QUANTITY, s.COST, s.SERVICE_GUID);
                           
                            scount++;
                        }
                    }

                    erp = new Rootobject_edit_request_prof
                    {
                        ResultData = new Resultdata_edit_request_prof
                        {
                            Result = "Success",
                            ErrNo = "0",
                            ID = i.ID,
                            COUNT = scount.ToString(),
                            ErrMsg = "Ваша заявка № " + i.ID + " успешно отправлена."
                        }
                    };
                }

                await _context.sp_QUICK_API_set_request_status.FromSqlRaw("sp_QUICK_API_set_request_status {0},{1}", param.profRequest.ID, param.profRequest.STATUS_ID).ToListAsync();
                await _context.sp_QUICK_API_request_change_status_autopilot.FromSqlRaw("sp_QUICK_API_request_change_status_autopilot {0},{1},{2},{3}", param.profRequest.ID, param.profRequest.STATUS_ID, "", param.profRequest.TOKEN_ID).ToListAsync();

                if (param.profRequest.STATUS_ID == "3")
                {
                    char[] delimiterChars = { ';', ',', '|' };
                    var farr = param.profRequest.DESC_FILES_STATUS.Split(delimiterChars);
                    foreach(var df in farr)
                    { 
                        if(df!="" && df.Contains("prev") == false) { 
                    await _context.sp_QUICK_API_insert_comment_prof.FromSqlRaw("sp_QUICK_API_insert_comment_prof {0},{1},{2},{3},{4}", param.profRequest.DESC_TEXT_STATUS, param.profRequest.ID, df, param.profRequest.TOKEN_ID, true).ToListAsync();
                        }
                        else if((df == "" || df == null) && df.Contains("prev") == false)
                        {
                            await _context.sp_QUICK_API_insert_comment_prof.FromSqlRaw("sp_QUICK_API_insert_comment_prof {0},{1},{2},{3},{4}", param.profRequest.DESC_TEXT_STATUS, param.profRequest.ID, df, param.profRequest.TOKEN_ID , true).ToListAsync();
                        }
                    }
                }
                else if(param.profRequest.STATUS_ID == "1")
                {
                    await _context.sp_QUICK_API_insert_comment_prof.FromSqlRaw("sp_QUICK_API_insert_comment_prof {0},{1},{2},{3}", "статус заявки изменен с «Отправлена» на «В работе»", param.profRequest.ID, param.profRequest.DESC_FILES_STATUS, param.profRequest.TOKEN_ID).ToListAsync();
                }
              
                return erp;
            }
            catch (Exception e)
            {
                erp = new Rootobject_edit_request_prof
                {
                    ResultData = new Resultdata_edit_request_prof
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
