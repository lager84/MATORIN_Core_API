using MATORIN_Core_API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MATORIN_Core_API.Controllers.Get_room_types.V2
{
    [ApiVersion("2")]
    [ApiExplorerSettings(GroupName = "v2")]
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class Get_room_typesController : Controller
    {

        private readonly TestDBContext _context;

        public Get_room_typesController(TestDBContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Получить список помещений.
        /// </summary>
        // POST api/<controller>
        [HttpPost]
        public async Task<ActionResult<Rootobject_get_room_types>> Post()
        {
            Rootobject_get_room_types rt = new Rootobject_get_room_types();
            List<ROOM_TYPES_get_room_types> lrt = new List<ROOM_TYPES_get_room_types>();
            try
            {
                var db = await _context.sp_QUICK_API_get_room_types_Result.FromSqlRaw("sp_QUICK_API_get_room_types").AsNoTracking().ToListAsync();


                if(db.Count == 0)
                {
                    rt = new Rootobject_get_room_types
                    {
                        ResultData = new Resultdata_get_room_types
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
                    lrt.Add(new ROOM_TYPES_get_room_types
                    {
                        ROOM_TYPE = i.ROOM_TYPE,
                        ROOM_TYPE_ID = i.ROOM_TYPE_ID.ToString(),
                        ACCOUNT_INFO = i.ACCOUNT_INFO
               
                    });

                    rt = new Rootobject_get_room_types
                    {
                        ResultData = new Resultdata_get_room_types
                        {
                            Result = "Success",
                            ErrNo = "0",
                            ErrMsg = "OK",
                            ROOM_TYPES = lrt.ToArray()
                        }
                    };
                }
                return rt;
            }
            catch (Exception e)
            {
                rt = new Rootobject_get_room_types
                {
                    ResultData = new Resultdata_get_room_types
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

