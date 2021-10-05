using MATORIN_Core_API.Models;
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

namespace MATORIN_Core_API.Controllers.Auth_prof.V2
{
    [ApiVersion("2")]
    [ApiExplorerSettings(GroupName = "v2")]
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class Auth_profController : Controller
    {

        private readonly TestDBContext _context;
        private readonly ILogger _logger;



        public Auth_profController(ILogger<Auth_profController> logger,TestDBContext context )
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
        ///     POST /Auth_prof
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
        public async Task<ActionResult<Rootobject_auth_prof>>Post_Auth_prof([FromBody]Params_auth_prof param)
        {

            // Пример Логирования какое хочешь
            //  _logger.LogInformation($"{Request.Scheme} , {Request.GetDisplayUrl().ToString()}, {param.login}, {param.pass}, {param.device_id}"); _logger.LogTrace($"{Request.Scheme} , {Request.GetDisplayUrl().ToString()}, {param.login}, {param.pass}, {param.device_id}");


            

            Rootobject_auth_prof lrq = new Rootobject_auth_prof();
            List<OBJECT_auth_prof> olist = new List<OBJECT_auth_prof>();
            List<sp_QUICK_API_auth_prof_Result> db = new List<sp_QUICK_API_auth_prof_Result>();
            try {

                var db_com = await _context.sp_QUICK_API_auth_prof_Result.FromSqlRaw("sp_QUICK_API_auth_prof {0},{1},{2}", param.login, param.pass, param.device_id).ToListAsync();

                if(db_com.Count == 0)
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

                    var db_uk = await _context.sp_QUICK_API_auth_prof_Result.FromSqlRaw("sp_QUICK_API_auth_prof {0},{1},{2}", param.login, param.pass, param.device_id).ToListAsync();
                   
                    if (db_uk.Count == 0)
                    {
                        lrq = new Rootobject_auth_prof
                        {
                            ResultData = new Resultdata_auth_prof
                            {
                                Result = "Fail",
                                ErrNo = "100.1",
                                ErrMsg = "Логин или пароль введены неверно.",
                                OBJECTS = new OBJECT_auth_prof[] { }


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
                    olist.Add(new OBJECT_auth_prof
                    {
                        ADDRESS = i.OBJECT_ADRESS,
                        OBJECT_GUID = i.LOTUS_GUID,
                        OBJECT_ID = i.OBJECT_ID.ToString(),
                        PROJECT_GUID = i.PROJECT_GUID,
                        
                    });

                    lrq = new Rootobject_auth_prof
                    {
                        ResultData = new Resultdata_auth_prof
                        {
                            ID = i.LOG_IN_ID.ToString(),
                            LOGIN = i.LOGIN,
                            TOKENID = i.TOKENID,
                            PHONE_NUMBER = i.PHONE_NUMBER,
                            PHOTO = i.PHOTO,
                            FIO = i.ACCOUNT_NAME,
                            EMAIL = i.E_MAIL,
                            IS_SUPPLIER = i.IS_SUPPLIER,
                            SUPP_GUID = i.SUPP_GUID,
                            APIurl = i.APIurl,
                            OBJECTS = olist.ToArray(),
                            Result = "Success",
                            ErrNo = "0",
                            ErrMsg = "OK"


                }

                    };
                }

                return lrq;

            }
            catch(Exception e)
            {

                lrq = new Rootobject_auth_prof
                {
                    ResultData = new Resultdata_auth_prof
                    {
                        Result = "Fail",
                        ErrNo = "666",
                        ErrMsg = e.Message,
                        OBJECTS = new OBJECT_auth_prof[] { }


                    }

                };
                return lrq;
            }

        }
    
    }
}
