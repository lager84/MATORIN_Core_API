using MATORIN_Core_API.Models;
using MATORIN_Core_API.Models.V2;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;


// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MATORIN_Core_API.Controllers.New_request_add2.V2
{
    [ApiVersion("2")]
    [ApiExplorerSettings(GroupName = "v2")]
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class New_request_addController : Controller
    {

        private readonly TestDBContext _context;
        private readonly ILogger _logger;



        public New_request_addController(ILogger<New_request_addController> logger,TestDBContext context )
        {
            _context = context;

            _logger = logger;

        }





        ///<summary>
        ///Отправка заявок ТЭО.
        ///</summary>
        /// <remarks>
        /// 
        /// {
        /// 
        /// 
        /// "description":"test",
        /// "destination":"",
        /// "files":"http://31.3.22.226:12480/Files/E7299074-8D0D-6E9F-4325-83940021C70A/27966dc2-c7cc-4c62-bc62-42f0f27b1cd4.jpeg",
        /// "phone_number":"88880008080",
        /// "tokenID":"E7299074-8D0D-6E9F-4325-83940021C70A",
        /// "work_kind":"490F9FEA-DB91-A9A4-4325-80F9006E94CC", (техническое - 7F49C2E1-5244-965B-4325-80F9006E2479, клиентская - 490F9FEA-DB91-A9A4-4325-80F9006E94CC)
        /// "workbegin":"",
        /// "workdate":"",
        /// "workend":""
        /// 
        /// 
        /// }
        /// 
        /// </remarks>
        [HttpPost]
        public async Task<ActionResult<Rootobject_new_request_add2>> Post_new_request_add2([FromBody] sp_QUICK_API_new_request_add2_param param)
        {

            // Пример Логирования какое хочешь
            //  _logger.LogInformation($"{Request.Scheme} , {Request.GetDisplayUrl().ToString()}, {param.login}, {param.pass}, {param.device_id}"); _logger.LogTrace($"{Request.Scheme} , {Request.GetDisplayUrl().ToString()}, {param.login}, {param.pass}, {param.device_id}");




            Rootobject_new_request_add2 lrq = new Rootobject_new_request_add2();
           

            try {

                var db = await _context.sp_QUICK_API_new_request_add2.FromSqlRaw("sp_QUICK_API_new_request_add2 {0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}, {8} ", 
                    param.tokenID , 
                    param.phone_number.Replace("__DEFAULT_VALUE__", ""),
                    param.description,
                    param.work_kind, 
                    param.files, 
                    param.workdate.Replace("__DEFAULT_VALUE__", "").Equals("") ? "" : DateTime.ParseExact(param.workdate, "dd.MM.yyyy", System.Globalization.CultureInfo.InvariantCulture).ToShortDateString(), 
                    param.workbegin.Replace("__DEFAULT_VALUE__", "").Replace("-", ":"),
                    param.workend.Replace("__DEFAULT_VALUE__", "").Replace("-", ":"), 
                    param.destination.Replace("__DEFAULT_VALUE__", "")).ToListAsync();

                if (db.Count == 0)
                {
                    lrq = new Rootobject_new_request_add2
                    {
                        ResultData = new ResultData_new_request_add2 { 
                            Result = "Fail",
                            ErrNo = "200.2",
                            ErrMsg = "Ошибка отправки заказа."
                        }

                    };

                    return lrq;
                }
                   


                    foreach (var i in db)
                {
                                    

                    lrq = new Rootobject_new_request_add2
                    {
                        ResultData = new ResultData_new_request_add2
                        {
                            Result = "Success",
                            ErrNo = "0",
                            ErrMsg = "Ваш заказ №" + i.NUMBER + " успешно добавлен.",
                            NUMBER = i.NUMBER,
                            ID = i.id.ToString(),
                            AUTHOR = i.AUTHOR,
                            OBJECT = i.OBJECT,
                            ROOM = i.ROOM,
                            CLIENT = i.CLIENT,
                            PHONE_NUMBER = i.PHONE_NUMBER,
                            WORK_KIND = i.WORK_KIND,
                            WORK_DESCR = i.WORK_DESCR,
                            COMMENT = i.COMMENT,
                            CRDATE = i.CRDATE.ToString()

                        }
                                               
                    };
                }

                return lrq;
                
            }
            catch(Exception e)
            {

                lrq = new Rootobject_new_request_add2
                {
                    ResultData = new ResultData_new_request_add2 { 
                   
                        Result = "Fail",
                        ErrNo = "666",
                        ErrMsg = e.Message,
                    }
                };
                return lrq;
            }

            
        }
    
    }
}
