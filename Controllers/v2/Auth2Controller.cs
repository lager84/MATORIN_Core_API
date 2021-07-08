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

namespace MATORIN_Core_API.Controllers.Auth2.V2
{
    [ApiVersion("2")]
    [ApiExplorerSettings(GroupName = "v2")]
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class Auth2Controller : Controller
    {

        private readonly TestDBContext _context;
        private readonly ILogger _logger;



        public Auth2Controller(ILogger<Auth2Controller> logger,TestDBContext context )
        {
            _context = context;

            _logger = logger;

        }





        ///<summary>
        ///Авторизация.
        ///</summary>
        /// <remarks>
        /// Тестовый запрос:
        ///
        ///     POST /Auth2
        ///     
        /// {
        /// 
        /// "login":"Login_779",
        /// 
        /// "pass":"123456Aa",
        /// 
        /// "device_id":"96ac803e-90ca-4cc5-8e49-658a6f8b3ba9", //Не обязательный
        /// 
        /// }
        /// 
        /// </remarks>
        [HttpPost]
        public async Task<ActionResult<Rootobject_sp_QUICK_API_auth>> Post_Auth2([FromBody] sp_QUICK_API_auth_param param)
        {

            // Пример Логирования какое хочешь
            //  _logger.LogInformation($"{Request.Scheme} , {Request.GetDisplayUrl().ToString()}, {param.login}, {param.pass}, {param.device_id}"); _logger.LogTrace($"{Request.Scheme} , {Request.GetDisplayUrl().ToString()}, {param.login}, {param.pass}, {param.device_id}");




            Rootobject_sp_QUICK_API_auth lrq = new Rootobject_sp_QUICK_API_auth();
            List<sp_QUICK_API_auth_Result> db = new List<sp_QUICK_API_auth_Result>();

            try {

                //_context.Database.GetDbConnection().ConnectionString = "Server = 172.20.20.58; Database = TestDB; User id = KVORUM; Password = kvorum1!; Trusted_Connection = False;";

                var db_com = await _context.sp_QUICK_API_auth_Result.FromSqlRaw("sp_QUICK_API_auth {0},{1},{2}", param.log, param.pass, param.device_id).ToListAsync();

                if (db_com[0].errNo == "100.2")
                {

                    var cs = _context.Database.GetDbConnection().ConnectionString.Split(";");

                    if (cs[0].ToString() == "Server=172.20.20.24")
                    {
                        _context.Database.GetDbConnection().ConnectionString = "Server = 172.20.20.58; Database = TestDB; User id = KVORUM; Password = kvorum1!; Trusted_Connection = False; ";
                    }
                    else
                    {
                        _context.Database.GetDbConnection().ConnectionString = "Server = 172.20.20.24; Database = TestDB; User id = KVORUM; Password = kvorum1!; Trusted_Connection = False; ";
                    }

                    var db_uk = await _context.sp_QUICK_API_auth_Result.FromSqlRaw("sp_QUICK_API_auth {0},{1},{2}", param.log, param.pass, param.device_id).ToListAsync();

                    if (db_uk[0].errNo == "100.2")
                    {
                        lrq = new Rootobject_sp_QUICK_API_auth
                        {
                            ResultData = new Resultdata_sp_QUICK_API_auth
                            {
                                Result = "Fail",
                                ErrNo = "100.1",
                                ErrMsg = "Логин или пароль введены неверно."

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
                   

                    lrq = new Rootobject_sp_QUICK_API_auth
                    {
                        ResultData = new Resultdata_sp_QUICK_API_auth
                        { 
                    Result = i.result,
                    ErrNo = i.errNo,
                    ErrMsg = i.errMsg,
                    TokenId = i.tokenID,
                    Name = i.name,
                    Phone = i.phone,
                    Photo = i.PHOTO,

                    }
                

                    };
                }

                return lrq;

            }
            catch(Exception e)
            {

                lrq = new Rootobject_sp_QUICK_API_auth
                {
                    ResultData = new Resultdata_sp_QUICK_API_auth
                    {
                        Result = "Fail",
                        ErrNo = "666",
                        ErrMsg = e.Message,
                        TokenId = "GLOBAL ERROR",
                        Name = "SERVER IS DOWN",
                        Phone = "?"



            }

                };
                return lrq;
            }

        }
    
    }
}
