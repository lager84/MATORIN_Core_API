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
    //[Authorize(Policy = "ApiScope")] Ключ trr = 125800
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class Get_accural_paymentsController : Controller
    {

        private readonly TestDBContext _context;
        private readonly ILogger _logger;



        public Get_accural_paymentsController(ILogger<Get_accural_paymentsController> logger,TestDBContext context )
        {
            _context = context;

            _logger = logger;

        }





        ///<summary>
        ///Квитанции.
        ///</summary>
        /// <remarks>
        /// 
        /// {
        /// 
        /// "id":"",
        /// "login":"221900",
        /// "month":"",
        /// "type":""
        ///
        /// }
        /// 
        /// </remarks>
        [HttpPost]
        public async Task<ActionResult<Rootobject_sp_QUICK_API_Get_accural_payments>> Post_Get_accural_payments([FromBody] sp_QUICK_API_Get_accural_payments_param param)
        {

            // Пример Логирования какое хочешь
            //  _logger.LogInformation($"{Request.Scheme} , {Request.GetDisplayUrl().ToString()}, {param.login}, {param.pass}, {param.device_id}"); _logger.LogTrace($"{Request.Scheme} , {Request.GetDisplayUrl().ToString()}, {param.login}, {param.pass}, {param.device_id}");




            Rootobject_sp_QUICK_API_Get_accural_payments lrq = new Rootobject_sp_QUICK_API_Get_accural_payments();
            List<Resultdata_sp_QUICK_API_Get_accural_payments> olist = new List<Resultdata_sp_QUICK_API_Get_accural_payments>();

            try {

                var db = await _context.sp_QUICK_API_Get_accural_payments.FromSqlRaw("sp_QUICK_API_Get_accural_payments {0} , {1}, {2}, {3}", param.id, param.login, param.month, param.type).ToListAsync();

                if (db.Count == 0)
                {
                    lrq = new Rootobject_sp_QUICK_API_Get_accural_payments
                    {
                        ResultData = new ResultData_Get_accural_payments { 
                            Result = "Fail",
                            ErrNo = "500.1",
                            ErrMsg = "Данных нет."
                        }

                    };

                    return lrq;
                }
                   


                    foreach (var i in db)
                {
                    olist.Add(new Resultdata_sp_QUICK_API_Get_accural_payments
                    {

                        ID = i.id.ToString(),
                    LS = i.LS,
                    ADDRESS = i.ADDRESS,
                    MONTH = i.MONTH,
                    SERVICE = i.SERVICE,
                    VOLUME = i.VOLUME.ToString(),
                    UNITS = i.UNITS.ToString(),
                    TARIFF = i.TARIFF.ToString(),
                    ONBEGIN = i.ONBEGIN.ToString(),
                    CONSTANT = i.CONSTANT.ToString(),
                    LGOTA = i.LGOTA.ToString(),
                    RECALC = i.RECALC.ToString(),
                    OVERALL = i.OVERALL.ToString(),
                    PAYMENTS = i.PAYMENTS.ToString(),
                    PAYDATE = i.PAYDATE,
                    SALDO = i.SALDO.ToString(),
                    ONEND = i.ONEND.ToString(),
                    PAYED = i.PAYED,
                    PAY_GUID = i.PAY_GUID,
                    PERCENT = i.PERCENT,
                    MASTER_SERVICE = i.MASTER_SERVICE,
                    SYS_NALOG = i.SYS_NALOG,
                    STAV_NALOG = i.STAV_NALOG,
                    APPLE_PAY_SHOPID = i.apple_pay_shopID,
                    APPLE_PAY_INFO = i.APPLE_PAY_INFO,
                    SHOP_ID = i.SHOP_ID,
                    INFO_TEXT = i.INFO_TEXT,
                    AFERT_TEXT = i.AFERT_TEXT,
                });

                    lrq = new Rootobject_sp_QUICK_API_Get_accural_payments
                    {
                        ResultData = new ResultData_Get_accural_payments
                        {
                            Result = "Success",
                            ErrNo = "0",
                            ErrMsg = "OK",
                            RECORDS = olist.ToArray()
                        }
                        
                        

                    };
                }

                return lrq;

            }
            catch(Exception e)
            {

                lrq = new Rootobject_sp_QUICK_API_Get_accural_payments { 
                ResultData = new ResultData_Get_accural_payments{ 
                   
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
