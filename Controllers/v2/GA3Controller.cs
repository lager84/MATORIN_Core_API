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

namespace MATORIN_Core_API.Controllers.GA3.V2
{
    [ApiVersion("2")]
    [ApiExplorerSettings(GroupName = "v2")]
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class GA3Controller : Controller
    {

        private readonly TestDBContext _context;
        private readonly ILogger _logger;



        public GA3Controller(ILogger<GA3Controller> logger,TestDBContext context )
        {
            _context = context;

            _logger = logger;

        }





        ///<summary>
        ///Получение списка счетов пользователя.
        ///</summary>
        /// <remarks>
        /// 
        /// "device_id":"96ac803e-90ca-4cc5-8e49-658a6f8b3ba9"
        /// 
        /// }
        /// 
        /// </remarks>
        [HttpPost]
        public async Task<ActionResult<Rootobject_get_accounts_by_device1>>Post_GA2([FromBody] sp_QUICK_API_get_accounts_by_device_params1 param)
        {

            // Пример Логирования какое хочешь
            //  _logger.LogInformation($"{Request.Scheme} , {Request.GetDisplayUrl().ToString()}, {param.login}, {param.pass}, {param.device_id}"); _logger.LogTrace($"{Request.Scheme} , {Request.GetDisplayUrl().ToString()}, {param.login}, {param.pass}, {param.device_id}");



            
            Rootobject_get_accounts_by_device1 lrq = new Rootobject_get_accounts_by_device1();
            List<Resultdata_get_accounts_by_device1> olist = new List<Resultdata_get_accounts_by_device1>();
            List<sp_QUICK_API_get_accounts_by_device_Result1> db = new List<sp_QUICK_API_get_accounts_by_device_Result1>();
            try {

                

                    var db_com = await _context.sp_QUICK_API_get_accounts_by_device_Result1.FromSqlRaw("sp_QUICK_API_get_accounts_by_device1 {0}", param.device_id).ToListAsync();

                


                if (db_com.Count == 0)
                {

                    var cs = _context.Database.GetDbConnection().ConnectionString.Split(";");

                    if (cs[0].ToString() == "Server=172.30.20.44")
                    {
                        _context.Database.GetDbConnection().ConnectionString = "Server = 172.30.20.57; Database = TestDB; User id = KVORUM; Password = kvorum1!; Trusted_Connection = False; ";
                    }
                    else
                    {
                        _context.Database.GetDbConnection().ConnectionString = "Server = 172.30.20.44; Database = TestDB; User id = KVORUM; Password = kvorum1!; Trusted_Connection = False; ";
                    }

                    var db_uk = await _context.sp_QUICK_API_get_accounts_by_device_Result1.FromSqlRaw("sp_QUICK_API_get_accounts_by_device1 {0}", param.device_id).ToListAsync();

                    
                    if(db_uk.Count == 0)
                    { 
                    lrq = new Rootobject_get_accounts_by_device1
                    {
                        ResultData = new ResultData_get_accounts_by_device1{ 
                            Result = "Success", //Для Паши
                            ErrNo = "500.1",
                            ErrMsg = "Нет лицевых счетов для отображения."
                        }

                    };

                    return lrq;
                    }                   
                    db = db_uk;
                }
                else
                {
                  
                    db = db_com;
                }
                   


                    foreach (var i in db)
                {
                    olist.Add(new Resultdata_get_accounts_by_device1
                    {
                        ID = i.id.ToString(),
                        LOGIN = i.LOGIN,
                        TOKEN_ID = i.TOKEN_ID,
                        DEVICE_ID = i.DEVICE_ID,
                        CITY = i.CITY,
                        ADDRESS = System.Text.RegularExpressions.Regex.Unescape(i.ADDRESS),
                        ADDRESS2 = System.Text.RegularExpressions.Regex.Unescape(i.ADDRESS),
                        EMAIL = i.EMAIL,
                        FIO = i.FIO,
                        ID2 = i.id2.ToString(),
                        LOGIN2 = i.LOGIN2,
                        ROOM = i.ROOM,
                        PHONE_NUMBER = i.PHONE,
                        PHOTO = i.PHOTO,
                        STATE_OPROSID = i.State_OprosID.ToString(),
                        TOKENID = i.TOKEN_ID2,
                        fLast = i.fLast,
                        typeLS = i.typeLS,
                        APIurl = i.APIurl,
                        OprosUrl = i.OprosUrl



    }) ;

                    lrq = new Rootobject_get_accounts_by_device1
                    {
                        ResultData = new ResultData_get_accounts_by_device1
                        {
                            Result = "Success",
                            ErrNo = "0",
                            ErrMsg = "OK",
                            ACCOUNTS = olist.ToArray(),
                        }
                        
                        

                    };
                }

                return lrq;

            }
            catch(Exception e)
            {

                lrq = new Rootobject_get_accounts_by_device1
                {
                    ResultData = new ResultData_get_accounts_by_device1 { 
                   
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
