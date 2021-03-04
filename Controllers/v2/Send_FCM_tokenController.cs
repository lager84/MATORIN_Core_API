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

namespace MATORIN_Core_API.Controllers.Send_FCM_token.V2
{
    [ApiVersion("2")]
    [ApiExplorerSettings(GroupName = "v2")]
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class Send_FCM_tokenController : Controller
    {

        private readonly TestDBContext _context;
        private readonly ILogger _logger;



        public Send_FCM_tokenController(ILogger<Send_FCM_tokenController> logger,TestDBContext context )
        {
            _context = context;

            _logger = logger;

        }





        ///<summary>
        ///Cинхронизация FireBaseToken, выполняется при каждом входе в приложение.
        ///</summary>
        /// <remarks>
        /// {
        /// 
        /// "tokenID":"E7299074-8D0D-6E9F-4325-83940021C70A",
        /// "login":"221900",
        /// "obj":"г.Москва, ул.Верхняя, д.20, корп.1 (квартиры), кв.900",
        /// "deviceID":"6ec63e2c-134a-42a6-8a43-28cfd720a731",
        /// "fcm_token":"dUqIwkeMSpyJfFOptHVErc:APA91bG67a5S0XVePkZqkGQc-8pfzwd5eGbA_mY-qFA-SN7tHMKWfTcSHMQs6UxPlWRvBEAgHUITkv6t-lPBFMuNE22rjYE6VEfQRKeUOvlcL-grHZToXMPAdJtgkjEobz6YSYqePs8u",
        /// "os":"android"
        /// 
        /// }
        /// 
        /// </remarks>
        [HttpPost]
        public async Task<ActionResult<Rootobject_new_fcm_token>> Post_Send_FCM_token([FromBody] Params_new_fcm_token param)
        {

            // Пример Логирования какое хочешь
            //  _logger.LogInformation($"{Request.Scheme} , {Request.GetDisplayUrl().ToString()}, {param.login}, {param.pass}, {param.device_id}"); _logger.LogTrace($"{Request.Scheme} , {Request.GetDisplayUrl().ToString()}, {param.login}, {param.pass}, {param.device_id}");




            Rootobject_new_fcm_token lrq = new Rootobject_new_fcm_token();
            //List<Resultdata_get_accounts_by_device> olist = new List<Resultdata_get_accounts_by_device>();

            try {

                var db = await _context.usp_QUICK_API_new_fcm_token.FromSqlRaw("usp_QUICK_API_new_fcm_token {0} , {1}, {2}, {3}, {4}, {5}", param.tokenID , param.login, param.obj , param.deviceID , param.fcm_token, param.os).ToListAsync();

                if (db[0].IDCOUNT == 0)
                {
                    lrq = new Rootobject_new_fcm_token
                    {
                        ResultData = new Resultdata_new_fcm_token
                        { 
                            Result = "Fail",
                            ErrNo = "300.4",
                            ErrMsg = "Ошибка регистрации FCM токена. PUSH сообщения будут недоступны"
                        }

                    };

                    return lrq;
                }

                else { 

               

                    lrq = new Rootobject_new_fcm_token
                    {
                        ResultData = new Resultdata_new_fcm_token
                        {
                            Result = "Success",
                            ErrNo = "0",
                            ErrMsg = "FCM токен успешно зарегистрирован!",


                        }



                    };
               

                return lrq;
                }
            }
            catch(Exception e)
            {

                lrq = new Rootobject_new_fcm_token
                {
                    ResultData = new Resultdata_new_fcm_token { 
                   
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
