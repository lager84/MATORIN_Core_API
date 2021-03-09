using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MATORIN_Core_API.Models.V2;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MATORIN_Core_API.Models.v2
{
    [ApiVersion("2")]
    [ApiExplorerSettings(GroupName = "v2")]
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class Change_suppreq_statusController : Controller
    {
        private readonly TestDBContext _context;

        public Change_suppreq_statusController(TestDBContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Редактирование статус заявки магазин.
        /// </summary>
        /// <remarks>
        /// Тестовый запрос:
        ///
        ///     POST /Change_suppreq_status
        ///     
        /// {
        /// 
        ///  "DESCRIPTION":"",
        ///  
        ///  "REQ_GUID":"c4354771-3b85-4b67-ac45-9a7fe7ea7ae1",
        ///  
        ///  "STATUS_ID":"2",
        ///  
        ///  "tokenID":"FB726D76-8BFF-4566-AF9B-103D3159787F"
        ///
        /// }
        /// 
       /// </remarks>
      // POST api/<controller>
    [HttpPost]
        public async Task<ActionResult<Rootobject_change_suppreq_status>> Post_change_suppreq_status([FromBody] usp_QUICK_API_change_suppreq_status_param param)
        {
            Rootobject_change_suppreq_status erp = new Rootobject_change_suppreq_status();

            try
            {
                var db = await _context.usp_QUICK_API_change_suppreq_status.FromSqlRaw("usp_QUICK_API_change_suppreq_status {0} , {1} , {2} , {3}", param.tokenID , param.REQ_GUID , param.STATUS_ID , param.DESCRIPTION).AsNoTracking().ToListAsync();

                if (db[0].ID == "0")
                {
                    erp = new Rootobject_change_suppreq_status
                    {
                        ResultData = new ResultData_change_suppreq_status
                        {
                            Result = "Fail",
                            ErrNo = "500.4",
                            ErrMsg = "Изменение статуса заявки произошло с ошибкой.",
                           
                        }
                    };

                    return erp;
                }

                if (db[0].ID != "0")
                {

                    ResultData_change_suppreq_status ret = new ResultData_change_suppreq_status();

                    switch (param.STATUS_ID)
                    {
                        case "1": //CANCEL
                            ret.ErrMsg = "Заявка отменена";
                            break;
                        case "6": //CLOSE
                            ret.ErrMsg = "Заявка закрыта";
                            break;
                        case "9": //RETURN
                            ret.ErrMsg = "Заявка возвращена в работу";
                            break;
                        default: //
                            ret.ErrMsg = "Статус заявки изменен";
                            break;
                    }

                    erp = new Rootobject_change_suppreq_status
                    {
                        ResultData = new ResultData_change_suppreq_status
                        {
                            Result = "Success",
                            ErrNo = "0",
                            ErrMsg = ret.ErrMsg
                        }
                    };
                    return erp;
                }
                else
                {
                    erp = new Rootobject_change_suppreq_status
                    {
                        ResultData = new ResultData_change_suppreq_status
                        {
                            Result = "Fail",
                            ErrNo = "700.4",
                            ErrMsg = "Изменение статуса заявки произошло с ошибкой."
                        }
                    };
                    return erp;
                }

            }
            catch (Exception e)
            {
                erp = new Rootobject_change_suppreq_status
                {
                    ResultData = new ResultData_change_suppreq_status
                    {
                        Result = "Fail",
                        ErrNo = "666",
                        ErrMsg = e.Message
                    }
                };
                return erp;

            }
        }

        
    }
}
