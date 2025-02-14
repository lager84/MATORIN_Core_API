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

namespace MATORIN_Core_API.Controllers.Auth2.V2
{
    [ApiVersion("2")]
    [ApiExplorerSettings(GroupName = "v2")]
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class Auth2Controller : Controller
    {

        private readonly TestDBContext _context;
       



        public Auth2Controller(TestDBContext context )
        {
            _context = context;
          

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
        /// "log":"Login_779",
        /// 
        /// "pass":"123456Aa",
        /// 
        /// "device_id":"96ac803e-90ca-4cc5-8e49-658a6f8b3ba9", //Не обязательный
        /// 
        /// }
        /// 
        /// </remarks>
        [HttpPost]
        public async Task<ActionResult<Rootobject<RD_sp_QUICK_API_auth>>> Post_Auth2([FromBody] sp_QUICK_API_auth_param param)
        {


            Rootobject<RD_sp_QUICK_API_auth> lrq = new Rootobject<RD_sp_QUICK_API_auth>();
            List<sp_QUICK_API_auth_Result> db;

            try {

                //_context.Database.GetDbConnection().ConnectionString = "Server = 172.20.20.58; Database = TestDB; User id = KVORUM; Password = kvorum1!; Trusted_Connection = False;";

                var db_com = await _context.sp_QUICK_API_auth_Result.FromSqlRaw("sp_QUICK_API_auth {0},{1},{2}", param.log, param.pass, param.device_id).ToListAsync();

                if (db_com[0].errNo == "100.2")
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

                    var db_uk = await _context.sp_QUICK_API_auth_Result.FromSqlRaw("sp_QUICK_API_auth {0},{1},{2}", param.log, param.pass, param.device_id).ToListAsync();

                    if (db_uk[0].errNo == "100.2")
                    {

                        lrq.ResultData = new RD_sp_QUICK_API_auth("Логин или пароль введены неверно.", "100.1", ErrMsg.Fail, null, null, null, null);
                 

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
                    lrq.ResultData = new RD_sp_QUICK_API_auth(i.errMsg , i.errNo, i.result, i.tokenID, i.name, i.phone, i.PHOTO);

                  
                }

                return lrq;

            }
            catch(Exception e)
            {
                lrq.ResultData = new RD_sp_QUICK_API_auth(e.Message, "666", ErrMsg.Fail, "GLOBAL ERROR", "SERVER IS DOWN", "?", null);
              
                return lrq;
            }

        }
    
    }
}
