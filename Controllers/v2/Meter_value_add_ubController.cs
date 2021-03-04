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

namespace MATORIN_Core_API.Controllers.GO2.V2
{
    [ApiVersion("2")]
    [ApiExplorerSettings(GroupName = "v2")]
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class Meter_value_add_ubController : Controller
    {

        private readonly TestDBContext _context;
        private readonly ILogger _logger;



        public Meter_value_add_ubController(ILogger<Meter_value_add_ubController> logger,TestDBContext context )
        {
            _context = context;

            _logger = logger;

        }





        ///<summary>
        ///Передача новых значений счетчиков.
        ///</summary>
        /// <remarks>
        /// 
        /// {
        /// 
        /// 
        /// "ID":"34968",
        /// "VALUE":"6001.005",
        /// "VALUE2":"",
        /// "VALUE3":""
        ///
        /// 
        /// }
        /// 
        /// </remarks>
    [HttpPost]
        public async Task<ActionResult<Rootobject_sp_QUICK_API_meter_value_add_ub>> Post_meter_value_add_ub([FromBody] sp_QUICK_API_meter_value_add_ub_param param)
        {

            // Пример Логирования какое хочешь
            //  _logger.LogInformation($"{Request.Scheme} , {Request.GetDisplayUrl().ToString()}, {param.login}, {param.pass}, {param.device_id}"); _logger.LogTrace($"{Request.Scheme} , {Request.GetDisplayUrl().ToString()}, {param.login}, {param.pass}, {param.device_id}");




            Rootobject_sp_QUICK_API_meter_value_add_ub lrq = new Rootobject_sp_QUICK_API_meter_value_add_ub();
            //List<Resultdata_get_accounts_by_device> olist = new List<Resultdata_get_accounts_by_device>();

            try {

                var db = await _context.sp_QUICK_API_meter_value_add_ub.FromSqlRaw("sp_QUICK_API_meter_value_add_ub {0} , {1}, {2} , {3}", param.ID , param.VALUE, param.VALUE2, param.VALUE3).ToListAsync();

                if (db.Count == 0)
                {
                    lrq = new Rootobject_sp_QUICK_API_meter_value_add_ub
                    {
                        ResultData = new ResultData_meter_value_add_ub
                        { 
                            Result = "Fail",
                            ErrNo = "300.5",
                            ErrMsg = "Передать показания не удалось. Попробуйте повторить попытку позже."
                        }

                    };

                    return lrq;
                }
                   


                    foreach (var i in db)
                {
                    if (i.ErrMsg == "VALUE")
                    {
                        lrq = new Rootobject_sp_QUICK_API_meter_value_add_ub
                        {
                            ResultData = new ResultData_meter_value_add_ub
                            {
                                Result = "Fail",
                                ErrNo = "400.1",
                                ErrMsg = "Показания не могут быть меньше предыдущих.",
                            }
                        };
                    }

                    else if(i.ErrMsg == "PERIOD")
                    {
                        lrq = new Rootobject_sp_QUICK_API_meter_value_add_ub
                        {
                            ResultData = new ResultData_meter_value_add_ub
                            {
                                Result = "Fail",
                                ErrNo = "400.1",
                                ErrMsg = "Срок подачи показаний с " + i.START  + " по " + i.STOP + " числа текущего месяца."
                            }
                        };
                    }

                    else if (i.ErrMsg == "POVERKA")
                    {
                        lrq = new Rootobject_sp_QUICK_API_meter_value_add_ub
                        {
                            ResultData = new ResultData_meter_value_add_ub
                            {
                                Result = "Fail",
                                ErrNo = "400.1",
                                ErrMsg = "Истек срок поверки счетчика.Дата поверки " + i.NEXT_DATE.ToString()
                            }
                        };
                    }
                    else
                    {
                        lrq = new Rootobject_sp_QUICK_API_meter_value_add_ub
                        {
                            ResultData = new ResultData_meter_value_add_ub
                            {
                                Result = "Success",
                                ErrNo = "0",
                                ErrMsg = i.ErrMsg
                            }
                        };
                    }
                  
               }

                return lrq;

            }
            catch(Exception e)
            {

                lrq = new Rootobject_sp_QUICK_API_meter_value_add_ub
                {
                    ResultData = new ResultData_meter_value_add_ub
                    {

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
