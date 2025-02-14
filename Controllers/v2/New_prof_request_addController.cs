using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MATORIN_Core_API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MATORIN_Core_API.Controllers.New_prof_request_add.V2
{
    [ApiVersion("2")]
    [ApiExplorerSettings(GroupName = "v2")]
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class New_prof_request_addController : Controller
    {
        private readonly TestDBContext _context;
        private readonly ILogger _logger;

        public New_prof_request_addController(ILogger<New_prof_request_addController> logger, TestDBContext context)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Добавление заявки.
        /// </summary>
        /// <remarks>
        /// Тестовый запрос:
        ///
        ///     POST /New_prof_request_add
        ///     
        /// {
        /// 
        /// "profRequest"
        /// 
        /// :{
        /// 
        /// "ENTRANCE":"1",
        /// 
        /// "FILES":"http://31.3.22.233/Files/76A093B4-30B6-4C22-8193-637BA406C73C/b121e294-53e6-4f23-9e33-6bf20d2b1de0.jpeg; http://31.3.22.233/Files/76A093B4-30B6-4C22-8193-637BA406C73C/8588c393-8c55-44e1-9794-9a4f312ce518.jpeg; http://31.3.22.233/Files/76A093B4-30B6-4C22-8193-637BA406C73C/a23c483b-acbc-449e-9a5d-94a1784fb985.pdf",
        /// 
        /// "FLOOR":"3",
        /// 
        /// "OBJECT_GUID":"16980732-62F3-AB62-4325-7F1F0047146D",
        /// 
        /// "REQUEST_TEXT":"trust tests",
        /// 
        /// "ROOM_NUMBER":"",
        /// 
        /// "ROOM_TYPE":"4",
        /// 
        /// "PLAN_END_DATE":"20200406",
        /// 
        /// "PLAN_END_TIME":"09:49:40"
        /// 
        /// "SERVICES"
        /// 
        /// :[{"COST":"1140.0",
        /// 
        /// "P_SERVICE_ID":"723",
        /// 
        /// "QUANTITY":"19.0",
        /// 
        /// "SERVICE_GUID":"B1B7B727-AA33-41FD-9556-2074372E70F1"},
        /// 
        /// {"COST":"180.0","P_SERVICE_ID":"721",
        /// 
        /// "QUANTITY":"1.0",
        /// 
        /// "SERVICE_GUID":"4A6B51A7-7622-4142-9D3B-7A8DD5AF745B"
        /// 
        /// }],
        /// 
        /// "TOKEN_ID":"76A093B4-30B6-4C22-8193-637BA406C73C"
        /// 
        /// }}
        /// 
        /// </remarks>

        // POST api/<controller>
        [HttpPost]
        public async Task<ActionResult<Rootobject_add_request_prof>> Post_add_request_prof([FromBody]Params_Rootobject_add_request_prof param)
        {

            Rootobject_add_request_prof arp = new Rootobject_add_request_prof();
            List<usp_QUICK_API_add_request_prof_Result> larp = new List<usp_QUICK_API_add_request_prof_Result>();
            int scount = 0;
            //string files = param.profRequest.FILES + ";" + param.profRequest.FILES.Replace(".jpeg", "_prev.jpeg");
            


            try
            {
                //if(param.profRequest.TOKEN_ID == "9A8F0199-77D9-4EA1-8403-590366933F6E")
                //{
                //    arp = new Rootobject_add_request_prof
                //    {
                //        ResultData = new Resultdata_add_request_prof
                //        {
                //            Result = "Fail",
                //            ErrNo = "200.2",
                //            ErrMsg = "Ошибка отправки заявки ПРОФ",
                //            ID = "-1",
                //            COUNT = "0",
                //        }
                //    };
                //    return arp;
                //}

                if (param.profRequest.SPECIALIST_ID == "")
                { 
                    var db = await _context.usp_QUICK_API_add_request_prof_Result.FromSqlRaw("usp_QUICK_API_add_request_prof {0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}, {8}, {9}, {10}, {11}",
                        param.profRequest.TOKEN_ID, param.profRequest.SPECIALIST_ID, param.profRequest.OBJECT_GUID, param.profRequest.ENTRANCE, param.profRequest.FLOOR, param.profRequest.ROOM_TYPE,
                        param.profRequest.ROOM_NUMBER, param.profRequest.REQUEST_TEXT, param.profRequest.FILES, param.profRequest.TOTAL_COST, param.profRequest.PLAN_END_DATE, param.profRequest.PLAN_END_TIME).ToListAsync();

               

                if (db.Count == 0 )
                {
                    arp = new Rootobject_add_request_prof
                    {
                        ResultData = new Resultdata_add_request_prof
                        {
                            Result = "Fail",
                            ErrNo = "200.2",
                            ErrMsg = "Ошибка отправки заявки ПРОФ",
                            ID = "-1",
                            COUNT = "0",
                        }
                    };
                    return arp;
                }

                foreach (var i in db)
                {
                    larp.Add(new usp_QUICK_API_add_request_prof_Result
                    {
                        ID = i.ID
                    });

                    if (param.profRequest.SERVICES.Count() > 0)
                    {
                        foreach (var s in param.profRequest.SERVICES)
                        {
                            var sdb = await _context.Database.ExecuteSqlRawAsync("usp_QUICK_API_add_service_prof {0},{1},{2},{3},{4}", i.ID, s.P_SERVICE_ID, s.QUANTITY, s.COST, s.SERVICE_GUID);

                            scount++;
                        }
                    }

                    arp = new Rootobject_add_request_prof
                    {
                        ResultData = new Resultdata_add_request_prof
                        {
                            Result = "Success",
                            ErrNo = "0",
                            ID = i.ID.ToString(),
                            COUNT = scount.ToString(),
                            ErrMsg = "Ваша заявка № " + i.ID + " успешно отправлена."
                        }
                    };
                }
                return arp;
                }
                else
                {

                    var db = await _context.sp_QUICK_API_new_request_add2.FromSqlRaw("sp_QUICK_API_new_request_add2 {0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}, {8}, {9}, {10}, {11}, {12} ",
               param.profRequest.TOKEN_ID,
               param.profRequest.SPECIALIST_ID,
               param.profRequest.PHONE_NUMBER.Replace("__DEFAULT_VALUE__", ""),
               param.profRequest.REQUEST_TEXT,
               "7F49C2E1-5244-965B-4325-80F9006E2479",// это гуид ТО
               param.profRequest.FILES,
               param.profRequest.PLAN_END_DATE.Replace("__DEFAULT_VALUE__", "").Equals("") ? "" : DateTime.ParseExact(param.profRequest.PLAN_END_DATE, "dd.MM.yyyy", System.Globalization.CultureInfo.InvariantCulture).ToShortDateString(),
               param.profRequest.PLAN_END_TIME.Replace("__DEFAULT_VALUE__", "").Replace("-", ":"),
               param.profRequest.PLAN_END_TIME.Replace("__DEFAULT_VALUE__", "").Replace("-", ":"),
               "PROF", 
               param.profRequest.PLAN_END_DATE , 
               param.profRequest.PLAN_END_TIME,
               param.profRequest.TOTAL_COST
               ).ToListAsync();

                    if (db.Count == 0)
                    {
                        arp = new Rootobject_add_request_prof
                        {
                            ResultData = new Resultdata_add_request_prof
                            {
                                Result = "Fail",
                                ErrNo = "200.2",
                                ErrMsg = "Ошибка отправки заявки ПРОФ",
                                ID = "-1",
                                COUNT = "0",
                            }
                        };
                        return arp;
                    }

                    foreach (var i in db)
                    {
                        larp.Add(new usp_QUICK_API_add_request_prof_Result
                        {
                            ID = Convert.ToInt64(i.NUMBER)
                        });

                        if (param.profRequest.SERVICES.Count() > 0)
                        {
                            foreach (var s in param.profRequest.SERVICES)
                            {
                                var sdb = await _context.Database.ExecuteSqlRawAsync("usp_QUICK_API_add_service_prof {0},{1},{2},{3},{4}", i.NUMBER, s.P_SERVICE_ID, s.QUANTITY, s.COST, s.SERVICE_GUID);

                                scount++;
                            }
                        }

                        arp = new Rootobject_add_request_prof
                        {
                            ResultData = new Resultdata_add_request_prof
                            {
                                Result = "Success",
                                ErrNo = "0",
                                ID = i.NUMBER,
                                COUNT = scount.ToString(),
                                ErrMsg = "Ваша заявка № " + i.NUMBER + " успешно отправлена."
                            }
                        };
                    }
                    return arp;


                }
            }
            catch (Exception e)
            {

                arp = new Rootobject_add_request_prof
                {
                    ResultData = new Resultdata_add_request_prof
                    {
                        Result = "Fail",
                        ErrNo = "666",
                        ErrMsg = e.Message
                    }
                };
                return arp;
            }
        }

      
    }
}
