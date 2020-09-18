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
    public class Get_room_by_tokenController : Controller
    {
        private readonly TestDBContext _context;

        public Get_room_by_tokenController(TestDBContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Получить список помещений c QR кодами.
        /// 
        /// 
        /// Тестовый запрос.
        /// 
        /// {"tokenId":"87F0C268-5FCA-44BA-8873-13FD9276C871"}
        /// 
        /// </summary>
        // POST api/<controller>
        [HttpPost]
        public async Task<ActionResult<Rootobject__get_room_by_token>> Post([FromBody]Params_get_room_by_token param)
        {
            Rootobject__get_room_by_token rt = new Rootobject__get_room_by_token();
            List<SPR_ROOM_QR> lrt = new List<SPR_ROOM_QR>();

            try
            {
                var db = await _context.sp_QUICK_API_get_room_by_token_Result.FromSqlRaw("sp_QUICK_API_get_room_by_token {0}", param.tokenId).ToListAsync();

                if (db.Count == 0)
                {
                    rt = new Rootobject__get_room_by_token
                    {
                        ResultData = new Resultdata__get_room_by_token
                        {
                            Result = "Fail",
                            ErrNo = "500.2",
                            ErrMsg = "Пустой список"
                        }
                    };
                    return rt;
                }

                foreach (var i in db)
                {
                    lrt.Add(new SPR_ROOM_QR
                    {
                        OBJECT_ID = i.OBJECT_ID.ToString(),
                        OBJECT_GUID = i.LOTUS_GUID,
                        ADRESS = i.ADRESS,
                        ROOM_NUMBER = i.ROOM_NUMBER,
                        ROOM_TYPE = i.ROOM_TYPE,
                        ROOM_GUID = i.ROOM_GUID,
                        QR_CODES = i.QR_CODES,
                        ENTRANCE = i.ENTRANCE,
                        FLOOR = i.FLOOR
                    });
                    rt = new Rootobject__get_room_by_token
                    {
                        ResultData = new Resultdata__get_room_by_token
                        {
                            
                            Result = "Success",
                            ErrNo = "0",
                            ErrMsg = "OK",
                            SPR_ROOM_QR= lrt.ToArray()
                        }
                    };
                    
                }
                return rt;

            }
            catch (Exception e)
            {
                rt = new Rootobject__get_room_by_token
                {
                    ResultData = new Resultdata__get_room_by_token
                    {
                        Result = "Fail",
                        ErrNo = "666",
                        ErrMsg = e.Message
                    }
                };
                return rt;
            }
        }

        
    }
}
