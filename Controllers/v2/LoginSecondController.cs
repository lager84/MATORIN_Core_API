using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MATORIN_Core_API.Models;
using MATORIN_Core_API.Models.V2;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MATORIN_Core_API.Controllers.v2
{
    [ApiVersion("2")]
    [ApiExplorerSettings(GroupName = "v2")]
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class LoginSecondController : Controller
    {

        private readonly KvorumContext _context;

        public LoginSecondController(KvorumContext context)
        {
            _context = context;
        }


        ///<summary>
        ///Авторизация Жители.
        ///</summary>
        /// <remarks>
        /// Тестовый запрос:
        ///
        ///     POST /LoginSecond
        ///     
        /// {
        /// 
        /// "sc":"Login_779",
        /// 
        /// "pass":"123456Aa",
        /// 
        /// "device_id":"2613000F-3BB9-4026-A892-9716F51E6D08",
        /// 
        /// }
        /// 
        /// </remarks>
        [HttpPost]
        public async Task<ActionResult<Rootobject_LoginSecond>> Post_LoginSecond([FromBody]Params_LoginSecond param)
        {
            Rootobject_LoginSecond rls = new Rootobject_LoginSecond();

            try
            {
                var db = await _context.LoginSecond_Result.FromSqlRaw("LoginSecond {0},{1},{2}", param.sc, param.pass, param.device_id ).ToListAsync();


                if (db[0].tokenId == "0")
                {
                    rls = new Rootobject_LoginSecond
                    {
                        ResultData = new Resultdata_LoginSecond
                        {
                            Result = "Fail",
                            ErrNo = "100.1",
                            ErrMsg = "Логин или пароль введены неверно.",                           


                        }
                    };

                    return rls;
                }

                foreach (var i in db)
                {
                    rls = new Rootobject_LoginSecond
                    {
                        ResultData = new Resultdata_LoginSecond
                        {
                            C_Score = i.C_Score,
                            EMAIL = i.EMAIL,
                            ErrMsg = i.ErrMsg,
                            ErrNo = i.ErrNo,
                            Flatno = i.Flatno,
                            ID = i.ID.ToString(),
                            login = i.login,
                            name = i.name,
                            Object_name = i.Object_name,
                            objId = i.objId.ToString(),
                            phone = i.phone,
                            photo = i.photo,
                            ProjectId = i.ProjectId.ToString(),
                            Result = i.result,
                            STATE_OPROSID = i.STATE_OPROSID,
                            tokenId = i.tokenId,
                            device_id = i.DEVICE_ID

                        }
                    };
                }
                return rls;


            }
            catch (Exception e)
            {
                rls = new Rootobject_LoginSecond
                {
                    ResultData = new Resultdata_LoginSecond
                    {
                        Result = "Fail",
                        ErrNo = "666",
                        ErrMsg = e.Message,                      


                    }

                };
                return rls;

            }

        }

      
    }
}
