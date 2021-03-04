using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MATORIN_Core_API.Models;
using MATORIN_Core_API.Models.V2;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MATORIN_Core_API.Controllers.v2
{
    [ApiVersion("2")]
    [ApiExplorerSettings(GroupName = "v2")]
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class Get_by_LSController : Controller
    {

        private readonly TestDBContext _context;
        private readonly ILogger _logger;

        public Get_by_LSController(ILogger<Get_by_LSController> logger, TestDBContext context)
        {
            _context = context;

            _logger = logger;
        }

        ///<summary>
        ///Лицевые счета.
        ///</summary>
        /// <remarks>
        /// Тестовый запрос:
        ///
        ///     POST /Get_by_LS
        ///     
        /// {
        /// 
        /// "object_id":"389",
        /// 
        /// "room":"5",
        /// 
        /// "roomT":"1"
        /// 
        /// }
        /// 
        /// </remarks>
        [HttpPost]
        public async Task<ActionResult<Rootobject_Inddata_prof>> Post_Inddata_prof([FromBody]sp_QUICK_API_get_Inddata_Params param)
        {

            Rootobject_Inddata_prof lrq = new Rootobject_Inddata_prof();
            List<sp_QUICK_API_get_Inddata_Result> olist = new List<sp_QUICK_API_get_Inddata_Result>();

            try
            {
                var db = await _context.sp_QUICK_API_get_Inddata_Result.FromSqlRaw("sp_QUICK_API_get_Inddata {0},{1},{2}", param.object_id, param.room, param.roomT).ToListAsync();

                if (db.Count == 0)
                {
                    lrq = new Rootobject_Inddata_prof
                    {
                        Result = "Fail",
                        ErrNo = "100.1",
                        ErrMsg = "Объект или квартира не привязана к Лицевому счету.",

                        ResultData = olist.ToArray()
                       
                    };

                    return lrq;
                }

                foreach (var i in db)
                {
                    olist.Add(new sp_QUICK_API_get_Inddata_Result
                    {
                        NUMBER = i.NUMBER,
                        ENTRANCE = i.ENTRANCE,
                        FLOOR = i.FLOOR,
                        FIRST_NAME = i.FIRST_NAME,
                        PHONE = i.PHONE,
                        TOKENID = i.TOKENID

                    });

                }

                lrq = new Rootobject_Inddata_prof
                {
                    Result = "Success",
                    ErrNo = "0",
                    ErrMsg = "OK",
                    ResultData = olist.ToArray()

                };

                return lrq;
                

            }
            catch (Exception e)
            {

                lrq = new Rootobject_Inddata_prof
                {
                    Result = "Fail",
                    ErrNo = "666",
                    ErrMsg = e.Message,

                    ResultData = olist.ToArray()

                };

                return lrq;
            }

        }

      
    }
}
