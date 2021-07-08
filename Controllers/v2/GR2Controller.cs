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

namespace MATORIN_Core_API.Controllers.GR2.V2
{
    [ApiVersion("2")]
    [ApiExplorerSettings(GroupName = "v2")]
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class GR2Controller : Controller
    {

        private readonly TestDBContext _context;
        private readonly ILogger _logger;



        public GR2Controller(ILogger<GR2Controller> logger,TestDBContext context )
        {
            _context = context;

            _logger = logger;

        }





        ///<summary>
        ///Истории заявок: заявки ТЭО, пропуска и заявки магазина.
        ///</summary>
        /// <remarks>
        ///
        /// 
        /// {
        /// "tokenID":"E7299074-8D0D-6E9F-4325-83940021C70A",
        /// "id":"13064",
        /// "cancel":"1"
        /// }
        /// 
        /// 
        /// </remarks>
       // [HttpPost("tokenID={tokenID}/id={id}/cancel={cancel}", Name = "GR2")]
       [HttpPost]
        public async Task<ActionResult<Rootobject_get_request>> Post_GR2([FromBody] sp_QUICK_API_get_request_Result_param param)
        {

            // Пример Логирования какое хочешь
            //  _logger.LogInformation($"{Request.Scheme} , {Request.GetDisplayUrl().ToString()}, {param.login}, {param.pass}, {param.device_id}"); _logger.LogTrace($"{Request.Scheme} , {Request.GetDisplayUrl().ToString()}, {param.login}, {param.pass}, {param.device_id}");




            Rootobject_get_request lrq = new Rootobject_get_request();
            List<Request_get_request> olist = new List<Request_get_request>();

            try {

                var db = await _context.sp_QUICK_API_get_request_Result.FromSqlRaw("sp_QUICK_API_get_request {0} , {1}, {2}" , param.tokenID, param.id, param.cancel).ToListAsync();

                if(param.cancel.Contains("1"))
                {
                    lrq = new Rootobject_get_request
                    {
                        ResultData = new ResultData_get_request
                        {
                            Result = "Success",
                            ErrNo = "0",
                            ErrMsg = "Заявка отменена.",
                            REQUESTS = new Request_get_request[] { }
                        }

                    };

                    return lrq;
                }
                
                
                if (db.Count == 0)
                {
                    lrq = new Rootobject_get_request
                    {
                        ResultData = new ResultData_get_request { 
                            Result = "Fail",
                            ErrNo = "500.1",
                            ErrMsg = "Нет заявок для отображения.",
                            REQUESTS = new Request_get_request[] { }
                        }

                    };

                    return lrq;
                }
                   


                    foreach (var i in db)
                {
                    olist.Add(new Request_get_request
                    {

                    ID = i.ID.ToString(),
                    AUTHOR = i.AUTHOR,
                    OBJECT = i.OBJECT,
                    ROOM = i.ROOM,
                    CLIENT = i.CLIENT,
                    STATUS = i.STATUS,
                    STATUS_NAME = i.STATUS_NAME,
                    PHONE_NUMBER = i.PHONE_NUMBER,
                    WORK_CAT = i.WORK_CAT,
                    WORK_KIND = i.WORK_KIND,
                    WORK_DESCR = i.WORK_DESCR,
                    COMMENT = i.COMMENT,
                    CRDATE = i.CRDATE.ToString(),
                    DESTINATION = i.DESTINATION,
                    STATUS_ID = i.STATUS_ID.ToString(),
                    WORKDATE = i.WORKDATE.ToString(),
                    WORKBEGIN = i.WORKBEGIN.ToString(),
                    WORKEND = i.WORKEND.ToString(),
                    FILES = i.FILES,

                });

                    lrq = new Rootobject_get_request
                    {
                        ResultData = new ResultData_get_request
                        {
                            Result = "Success",
                            ErrNo = "0",
                            ErrMsg = "OK",  
                            REQUESTS = olist.ToArray(),
                        }
                        
                        

                    };
                }

                return lrq;

            }
            catch(Exception e)
            {

                lrq = new Rootobject_get_request { 
                    ResultData = new ResultData_get_request  { 
                   
                        Result = "Fail",
                        ErrNo = "666",
                        ErrMsg = e.Message,
                        REQUESTS = new Request_get_request[] { }
                    }
                };
                return lrq;
            }

        }
    
    }
}
