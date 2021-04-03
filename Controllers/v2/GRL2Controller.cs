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

namespace MATORIN_Core_API.Controllers.GRL2.V2
{
    [ApiVersion("2")]
    [ApiExplorerSettings(GroupName = "v2")]
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class GRL2Controller : Controller
    {

        private readonly TestDBContext _context;
        private readonly ILogger _logger;



        public GRL2Controller(ILogger<GRL2Controller> logger,TestDBContext context )
        {
            _context = context;

            _logger = logger;

        }





        ///<summary>
        ///Истории заявок: заявки ТЭО, пропуска и заявки магазина.
        ///</summary>
        /// <remarks>
        ///
        /// {
        /// 
        /// "tokenid":"96ac803e-90ca-4cc5-8e49-658a6f8b3ba9"
        /// 
        /// }
        /// 
        /// </remarks>
        [HttpPost("tokenID={tokenID}", Name = "GRL2")]
        public async Task<ActionResult<Rootobject_get_request_list3>> Post_GRL2([FromRoute] string tokenID)
        {

            // Пример Логирования какое хочешь
            //  _logger.LogInformation($"{Request.Scheme} , {Request.GetDisplayUrl().ToString()}, {param.login}, {param.pass}, {param.device_id}"); _logger.LogTrace($"{Request.Scheme} , {Request.GetDisplayUrl().ToString()}, {param.login}, {param.pass}, {param.device_id}");




            Rootobject_get_request_list3 lrq = new Rootobject_get_request_list3();
            List<Resultdata_get_request_list3> olist = new List<Resultdata_get_request_list3>();

            try {

                var db = await _context.sp_QUICK_API_get_request_list3.FromSqlRaw("sp_QUICK_API_get_request_list3 {0}", tokenID).ToListAsync();

                if (db.Count == 0)
                {
                    lrq = new Rootobject_get_request_list3
                    {
                        ResultData = new ResultData_get_request_list3 { 
                            Result = "Fail",
                            ErrNo = "500.1",
                            ErrMsg = "Нет лицевых счетов для отображения."
                        }

                    };

                    return lrq;
                }
                   


                    foreach (var i in db)
                {
                    olist.Add(new Resultdata_get_request_list3
                    {

                        NUMBER = i.NUMBER,
                    ID = i.ID,
                    GUID = i.GUID,
                    AUTHOR = i.AUTHOR,
                    OBJECT = i.OBJECT,
                    ROOM = i.ROOM,
                    CLIENT = i.CLIENT,
                    STATUS = i.STATUS,
                    PHONE_NUMBER = i.PHONE_NUMBER,
                    WORK_CAT = i.WORK_CAT,
                    WORK_KIND = i.WORK_KIND,
                    WORK_DESCR = i.WORK_DESCR,
                    COMMENT = i.COMMENT,
                    CRDATE = i.CRDATE2.ToString(),
                    STATUS_NAME = i.STATUS_NAME,
                    DESTINATION = i.DESTINATION,
                    STATUS_ID = i.STATUS_ID.ToString(),
                    WORKDATE = i.WORKDATE.ToString(),
                    WORKBEGIN = i.WORKBEGIN.ToString(),
                    WORKEND = i.WORKEND.ToString(),
                    FILES = i.FILES,
                    PAYED = i.PAYED,
                    PAYMENT_SUMM = i.PAYMENT_SUMM,
                    ICON = i.ICON,

                });

                    lrq = new Rootobject_get_request_list3
                    {
                        ResultData = new ResultData_get_request_list3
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

                lrq = new Rootobject_get_request_list3
                {
                    ResultData = new ResultData_get_request_list3 { 
                   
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
