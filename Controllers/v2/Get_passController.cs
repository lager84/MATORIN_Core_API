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

namespace MATORIN_Core_API.Controllers.Get_pass.V2
{
    [ApiVersion("2")]
    [ApiExplorerSettings(GroupName = "v2")]
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class Get_passController : Controller
    {

        private readonly TestDBContext _context;
        private readonly ILogger _logger;



        public Get_passController(ILogger<Get_passController> logger,TestDBContext context )
        {
            _context = context;

            _logger = logger;

        }





        ///<summary>
        ///Получение списка пропусков.
        ///</summary>
        /// <remarks>
        /// 
        /// {"ID" :"14164", "tokenID": "E7299074-8D0D-6E9F-4325-83940021C70A","login": "221900"}
        /// 
        /// }
        /// 
        /// </remarks>
        [HttpPost]
        public async Task<ActionResult<Rootobject_sp_QUICK_API_get_pass>> Post_Get_pass([FromBody] sp_QUICK_API_get_pass_param param)
        {

            // Пример Логирования какое хочешь
            //  _logger.LogInformation($"{Request.Scheme} , {Request.GetDisplayUrl().ToString()}, {param.login}, {param.pass}, {param.device_id}"); _logger.LogTrace($"{Request.Scheme} , {Request.GetDisplayUrl().ToString()}, {param.login}, {param.pass}, {param.device_id}");




            Rootobject_sp_QUICK_API_get_pass lrq = new Rootobject_sp_QUICK_API_get_pass();
            List<One_pass> olist = new List<One_pass>();
            

            try {

                var db = await _context.sp_QUICK_API_get_pass_Result.FromSqlRaw("sp_QUICK_API_get_pass {0} , {1}, {2}", param.tokenID , param.login , param.ID).ToListAsync();

                if (db.Count == 0)
                {
                    lrq = new Rootobject_sp_QUICK_API_get_pass
                    {
                        ResultData = new ResultData_sp_QUICK_API_get_pass{
                        Result = "Fail",
                        ErrNo = "300.1",
                        ErrMsg = "Невозможно отобразить заявку на допуск №" + param.ID
                }

                    };

                    return lrq;
                }
                   


                    foreach (var i in db)
                {
                    olist.Add(new One_pass
                    {

                    PERSON_CAR = i.PERSON_CAR.ToString(),
                    NAME = i.NAME,
                    CAR_MODEL = i.CAR_MODEL,
                    CAR_NUMBER = i.CAR_NUMBER,
                    PARKING_TYPE = i.PARKING_TYPE,
                    CAR_PARKING_NUMBER = i.CAR_PARKING_NUMBER,
                    CAR_TYPE = i.CAR_TYPE,
                    phone = i.PHONE,
                    tokenID = i.slaveID.ToString()

                });

                    lrq = new Rootobject_sp_QUICK_API_get_pass
                    {
                        ResultData = new ResultData_sp_QUICK_API_get_pass
                        {
                    ID = i.ID.ToString(),
                    tokenID = i.TOKENID,
                    login = i.LOGIN,
                    STATUS = i.STATUS,
                    AUTHOR = i.AUTHOR,                 
                    ROOM = i.ROOM,
                    CLIENT = i.CLIENT,
                    phone = i.PHONE_NUMBER,
                    comment = i.COMMENT,
                    FILES = i.FILES,
                    OBJECT = i.OBJECT,
                    PASSES = olist.ToArray(),
                    CRDATE = i.CRDATE.ToString(),
                    PASS_FOR = i.PASS_FOR,
                    PASS_TYPE = i.PASS_TYPE,
                    DATE_FROM = i.DATE_FROM.ToString(),
                    DATE_TO = i.DATE_TO.ToString(),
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

                lrq = new Rootobject_sp_QUICK_API_get_pass
                {
                    ResultData = new ResultData_sp_QUICK_API_get_pass { 
                   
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
