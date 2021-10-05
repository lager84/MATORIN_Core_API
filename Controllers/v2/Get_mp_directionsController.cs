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

namespace MATORIN_Core_API.Controllers.GA2.V2
{
    [ApiVersion("2")]
    [ApiExplorerSettings(GroupName = "v2")]
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class Get_mp_directionsController : Controller
    {

        private readonly TestDBContext _context;
        private readonly ILogger _logger;



        public Get_mp_directionsController(ILogger<Get_mp_directionsController> logger,TestDBContext context )
        {
            _context = context;

            _logger = logger;

        }





        ///<summary>
        ///Направления в магазине.
        ///</summary>
        /// <remarks>
        /// 
        /// "tokenid":"96ac803e-90ca-4cc5-8e49-658a6f8b3ba9"
        /// 
        /// }
        /// 
        /// </remarks>
        [HttpPost]
        public async Task<ActionResult<Rootobject_sp_QUICK_API_get_mp_directions>> Post_get_mp_directions([FromBody] sp_QUICK_API_get_mp_directions_param param)
        {

            // Пример Логирования какое хочешь
            //  _logger.LogInformation($"{Request.Scheme} , {Request.GetDisplayUrl().ToString()}, {param.login}, {param.pass}, {param.device_id}"); _logger.LogTrace($"{Request.Scheme} , {Request.GetDisplayUrl().ToString()}, {param.login}, {param.pass}, {param.device_id}");




            Rootobject_sp_QUICK_API_get_mp_directions lrq = new Rootobject_sp_QUICK_API_get_mp_directions();
            List<Resultdata_sp_QUICK_API_get_mp_directions> olist = new List<Resultdata_sp_QUICK_API_get_mp_directions>();

            try {

                var db = await _context.sp_QUICK_API_get_mp_directions.FromSqlRaw("sp_QUICK_API_get_mp_directions {0}", param.tokenID).ToListAsync();

                if (db.Count == 0)
                {
                    lrq = new Rootobject_sp_QUICK_API_get_mp_directions
                    {
                        ResultData = new ResultData_get_mp_directions { 
                            Result = "Fail",
                            ErrNo = "500.22",
                            ErrMsg = "Отсутствуют разделы для Вашего дома. Обратитесь к управляющему."
                        }

                    };

                    return lrq;
                }
                   


                    foreach (var i in db)
                {
                    olist.Add(new Resultdata_sp_QUICK_API_get_mp_directions
                    { 
                        
                   // ID = i.id.ToString(),
                    NAME = i.NAME,
                    GUID = i.GUID.ToString(),
                    ICON = i.ICON,
                   // VISIBLE = i.VISIBLE.ToString(),

                });

                    lrq = new Rootobject_sp_QUICK_API_get_mp_directions
                    {
                        ResultData = new ResultData_get_mp_directions
                        {
                            Result = "Success",
                            ErrNo = "0",
                            ErrMsg = "OK",
                            DIRECTIONS = olist.ToArray(),
                        }
                        
                        

                    };
                }

                return lrq;

            }
            catch(Exception e)
            {

                lrq = new Rootobject_sp_QUICK_API_get_mp_directions
                {
                    ResultData = new ResultData_get_mp_directions { 
                   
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
