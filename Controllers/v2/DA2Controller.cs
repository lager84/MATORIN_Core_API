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

namespace MATORIN_Core_API.Controllers.DA2.V2
{
    [ApiVersion("2")]
    [ApiExplorerSettings(GroupName = "v2")]
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class DA2Controller : Controller
    {

        private readonly TestDBContext _context;
        private readonly ILogger _logger;



        public DA2Controller(ILogger<DA2Controller> logger,TestDBContext context )
        {
            _context = context;

            _logger = logger;

        }





        ///<summary>
        ///Удаление ЛС.
        ///</summary>
        /// <remarks>
        ///
        /// 
        /// 
        ///{
        ///
        ///"id" : "40050"
        ///
        ///}
        /// 
        /// 
        /// 
        /// </remarks>
    [HttpPost]
        public async Task<ActionResult<Rootobject_sp_QUICK_API_del_account_by_id>> Post_DA2([FromBody] sp_QUICK_API_del_account_by_id_param param)
        {

            // Пример Логирования какое хочешь
            //  _logger.LogInformation($"{Request.Scheme} , {Request.GetDisplayUrl().ToString()}, {param.login}, {param.pass}, {param.device_id}"); _logger.LogTrace($"{Request.Scheme} , {Request.GetDisplayUrl().ToString()}, {param.login}, {param.pass}, {param.device_id}");




            Rootobject_sp_QUICK_API_del_account_by_id lrq = new Rootobject_sp_QUICK_API_del_account_by_id();
            

            try {

                var db = await _context.sp_QUICK_API_del_account_by_id_Result.FromSqlRaw("sp_QUICK_API_del_account_by_id {0}", param.id ).ToListAsync();

                if(db.Count == 0)
                {
                    lrq = new Rootobject_sp_QUICK_API_del_account_by_id
                    {
                        ResultData = new Resultdata_sp_QUICK_API_del_account_by_id
                        {
                            Result = "Fail",
                            ErrNo = "300.2",
                            ErrMsg = "Не удалось удалить лицевой счет."

                        }
                    };

                    return lrq;
                }

               
                    foreach (var i in db)
                {
                   

                    lrq = new Rootobject_sp_QUICK_API_del_account_by_id
                    {
                        ResultData = new Resultdata_sp_QUICK_API_del_account_by_id
                        {
                            Result = "Success",
                            ErrNo = "0",
                            ErrMsg = "Лицевой счет удален!",  
                           
                        }
                        
                        
                    };
                }

                return lrq;

            }
            catch(Exception e)
            {

                lrq = new Rootobject_sp_QUICK_API_del_account_by_id
                { 
                    ResultData = new Resultdata_sp_QUICK_API_del_account_by_id  { 
                   
                        Result = "Fail",
                        ErrNo = "666",
                        ErrMsg = e.Message                       
                    }
                };
                return lrq;
            }

        }
    
    }
}
