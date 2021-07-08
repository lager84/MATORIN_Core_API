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

namespace MATORIN_Core_API.Controllers.EA2.V2
{
    [ApiVersion("2")]
    [ApiExplorerSettings(GroupName = "v2")]
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class EA2Controller : Controller
    {

        private readonly TestDBContext _context;
        private readonly ILogger _logger;



        public EA2Controller(ILogger<EA2Controller> logger,TestDBContext context )
        {
            _context = context;

            _logger = logger;

        }





        ///<summary>
        ///Получение общей информации пользователя при загрузке приложения.
        ///</summary>
        /// <remarks>
        /// {
        /// 
        /// "tokenID":"96ac803e-90ca-4cc5-8e49-658a6f8b3ba9"
        /// 
        /// }
        /// 
        /// </remarks>
        [HttpPost]
        public async Task<ActionResult<Rootobject_sp_QUICK_API_get_profile>> Post_EA2([FromBody] sp_QUICK_API_get_profile_param param)
        {

            // Пример Логирования какое хочешь
            //  _logger.LogInformation($"{Request.Scheme} , {Request.GetDisplayUrl().ToString()}, {param.login}, {param.pass}, {param.device_id}"); _logger.LogTrace($"{Request.Scheme} , {Request.GetDisplayUrl().ToString()}, {param.login}, {param.pass}, {param.device_id}");




            Rootobject_sp_QUICK_API_get_profile lrq = new Rootobject_sp_QUICK_API_get_profile();
            //List<Resultdata_get_accounts_by_device> olist = new List<Resultdata_get_accounts_by_device>();

            try {

                var db = await _context.sp_QUICK_API_get_profile.FromSqlRaw("sp_QUICK_API_get_profile {0}", param.ID).ToListAsync();

                if (db.Count == 0)
                {
                    lrq = new Rootobject_sp_QUICK_API_get_profile
                    {
                        ResultData = new ResultData_sp_QUICK_API_get_profile
                        { 
                            Result = "Fail",
                            ErrNo = "500.1",
                            ErrMsg = "Нет данных для отображения."
                        }

                    };

                    return lrq;
                }
                   


                    foreach (var i in db)
                {
                    

                    lrq = new Rootobject_sp_QUICK_API_get_profile
                    {
                        ResultData = new ResultData_sp_QUICK_API_get_profile
                        {
                             ID = i.id.ToString() ,
                             LOGIN = i.LOGIN ,
                             ADDRESS = i.ADDRESS ,
                             TOKENID = i.TOKEN_ID ,
                             PHONE_NUMBER = i.PHONE ,
                             PHOTO = i.PHOTO ,
                             FIO = i.FIO ,
                             EMAIL = i.EMAIL ,
                             ROOM = i.ROOM ,
                             Object_name = i.ADDRESS ,
                             Flatno = i.ROOM ,
                             STATE_OPROSID = i.State_OprosID.ToString() ,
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

                lrq = new Rootobject_sp_QUICK_API_get_profile
                {
                    ResultData = new ResultData_sp_QUICK_API_get_profile{ 
                   
                        Result = "Fail",
                        ErrNo = "666",
                        ErrMsg = e.Message,
                        STATE_OPROSID = "1"
            }
                };
                return lrq;
            }

        }
    
    }
}
