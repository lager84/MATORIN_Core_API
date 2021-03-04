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

namespace MATORIN_Core_API.Controllers.GA2.V2
{
    [ApiVersion("2")]
    [ApiExplorerSettings(GroupName = "v2")]
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class Get_meter_list_ubController : Controller
    {

        private readonly TestDBContext _context;
        private readonly ILogger _logger;



        public Get_meter_list_ubController(ILogger<Get_meter_list_ubController> logger,TestDBContext context )
        {
            _context = context;

            _logger = logger;

        }





        ///<summary>
        ///Получение списка счетчиков.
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
        [HttpPost]
        public async Task<ActionResult<Rootobject_sp_QUICK_API_get_meter>> Post_Get_meter_list_ub([FromBody] sp_QUICK_API_get_meter_param param)
        {

            // Пример Логирования какое хочешь
            //  _logger.LogInformation($"{Request.Scheme} , {Request.GetDisplayUrl().ToString()}, {param.login}, {param.pass}, {param.device_id}"); _logger.LogTrace($"{Request.Scheme} , {Request.GetDisplayUrl().ToString()}, {param.login}, {param.pass}, {param.device_id}");




            Rootobject_sp_QUICK_API_get_meter lrq = new Rootobject_sp_QUICK_API_get_meter();
            List<Resultdata_sp_QUICK_API_get_meter> olist = new List<Resultdata_sp_QUICK_API_get_meter>();

            try {

                var db = await _context.sp_QUICK_API_get_meter_list_ub.FromSqlRaw("sp_QUICK_API_get_meter_list_ub {0}", param.tokenID).ToListAsync();

                if (db.Count == 0)
                {
                    lrq = new Rootobject_sp_QUICK_API_get_meter
                    {
                        ResultData = new ResultData_sp_QUICK_API_get_meter { 
                            Result = "Fail",
                            ErrNo = "300.1",
                            ErrMsg = "Ваши счетчики не были зарегистрированы в системе."
                        }

                    };

                    return lrq;
                }
                   


                    foreach (var i in db)
                {
                    olist.Add(new Resultdata_sp_QUICK_API_get_meter
                    {                       
                     USER_ID = i.USER_ID,
                    ID = i.ID.ToString(),
                    TYPE = i.TYPE,
                    METER_NUMBER = i.METER_NUMBER,
                    TARIFFS = i.TARIFFS.ToString(),
                    PREVIOUS_DATE_CONTROL = i.PREVIOUS_DATE_CONTROL.ToString(),
                    NEXT_DATE_CONTROL = i.NEXT_DATE_CONTROL.ToString(),
                    DATE = i.DATE.ToString(),
                    VALUE = i.VALUE.ToString(),
                    VALUE2 = i.VALUE2.ToString(),
                    VALUE3 = i.VALUE3.ToString(),
                    IS_AUTO = i.IS_AUTO,
                });

                    lrq = new Rootobject_sp_QUICK_API_get_meter
                    {
                        ResultData = new ResultData_sp_QUICK_API_get_meter
                        {
                            Result = "Success",
                            ErrNo = "0",
                            ErrMsg = "OK",
                            METERS = olist.ToArray(),
                            START_CNTR = i.START_CNTR.ToString(),
                            STOP_CNTR = i.STOP_CNTR.ToString()
                        }
                        
                        

                    };
                }

                return lrq;

            }
            catch(Exception e)
            {

                lrq = new Rootobject_sp_QUICK_API_get_meter { 
                ResultData = new ResultData_sp_QUICK_API_get_meter { 
                   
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
