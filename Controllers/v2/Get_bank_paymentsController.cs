using MATORIN_Core_API.Models;
using MATORIN_Core_API.Models.v2;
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
    public class Get_bank_paymentsController : Controller
    {

        private readonly TestDBContext _context;
        private readonly ILogger _logger;
        



        public Get_bank_paymentsController(ILogger<Get_bank_paymentsController> logger,TestDBContext context )
        {
            _context = context;

            _logger = logger;

          

        }





        ///<summary>
        ///Оплаты.
        ///</summary>
        /// <remarks>
        /// 
        /// {
        /// 
        /// "login":"221900"
        /// 
        /// }
        /// 
        /// </remarks>
        [HttpPost]
        public async Task<ActionResult<Rootobject_sp_QUICK_API_Get_bank_payments>> Post_Get_bank_payments([FromBody] sp_QUICK_API_Get_bank_payments_param param)
        {

            // Пример Логирования какое хочешь
            //  _logger.LogInformation($"{Request.Scheme} , {Request.GetDisplayUrl().ToString()}, {param.login}, {param.pass}, {param.device_id}"); _logger.LogTrace($"{Request.Scheme} , {Request.GetDisplayUrl().ToString()}, {param.login}, {param.pass}, {param.device_id}");



            //ResultData_Get_bank_payments rgbp = new ResultData_Get_bank_payments(new ResultData() , new Resultdata_sp_QUICK_API_Get_bank_payments { new Resultdata_sp_QUICK_API_Get_bank_payments() });

           //rgbp;
            

            List<Resultdata_sp_QUICK_API_Get_bank_payments> olist = new List<Resultdata_sp_QUICK_API_Get_bank_payments>();
            Rootobject_sp_QUICK_API_Get_bank_payments lrq = new Rootobject_sp_QUICK_API_Get_bank_payments();

            try
            {

                var db = await _context.sp_QUICK_API_Get_bank_payments.FromSqlRaw("sp_QUICK_API_Get_bank_payments {0} ", param.login).ToListAsync();

                if (db.Count == 0)
                {


                    lrq = new Rootobject_sp_QUICK_API_Get_bank_payments
                    {

                        ResultData = new ResultData_Get_bank_payments
                        {
                            ErrMsg = "Fail",
                            ErrNo = "500.1",
                            Result = "Данных по оплатам нет."

                        }
                    };


                    return lrq;
                }





                foreach (var i in db)
                {
                    olist.Add(new Resultdata_sp_QUICK_API_Get_bank_payments
                    {
                        ID = i.id.ToString(),
                        PAY_DATE = i.PAY_DATE.ToString(),
                        PAY_TIME = i.PAY_TIME,
                        SOURCE = i.SOURCE,
                        PAY_SUMM = i.PAY_SUMM.ToString(),
                        FIO = i.FIO,
                        CUSTOM = i.CUSTOM,

                    });

                }

               

                lrq = new Rootobject_sp_QUICK_API_Get_bank_payments {
                    ResultData = new ResultData_Get_bank_payments { 
                ErrMsg = "OK",
                ErrNo = "0",
                RECORDS = olist.ToArray(),
                Result = "Success"
                    } };




                return  lrq;
            }
            catch(Exception e)
            {
                lrq = new Rootobject_sp_QUICK_API_Get_bank_payments { 
                    ResultData = new ResultData_Get_bank_payments { 
                        ErrMsg = "Fail", 
                        ErrNo = "666",
                        Result = e.Message 
                    } } ;
               
               return lrq;
            }

        }
    
    }
}
