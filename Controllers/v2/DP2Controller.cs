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
    public class DP2Controller : Controller
    {
        private readonly TestDBContext _context;

        public DP2Controller(TestDBContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Удаление фото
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
        public async Task<ActionResult<Rootobject_usp_QUICK_API_del_photo>> Post_Update_profile([FromQuery] string tokenID)
        {
            Rootobject_usp_QUICK_API_del_photo erp = new Rootobject_usp_QUICK_API_del_photo();

            try
            {
                var db = await _context.usp_QUICK_API_del_photo.FromSqlRaw("usp_QUICK_API_del_photo {0}", tokenID ).AsNoTracking().ToListAsync();

                if (db.Count()>0)
                {
                    erp = new Rootobject_usp_QUICK_API_del_photo
                    {
                        ResultData = new Resultdata_usp_QUICK_API_del_photo
                        {
                            Result = "Success",
                            ErrNo = "0",
                            ErrMsg = "Фото в профиле удалено!",

                        }
                    };

                    return erp;
                }
                else
                {
                    erp = new Rootobject_usp_QUICK_API_del_photo
                    {
                        ResultData = new Resultdata_usp_QUICK_API_del_photo
                        {
                            Result = "Fail",
                            ErrNo = "300.2",
                            ErrMsg = "Не удалось удалить фото в профиле!"

                        }       
                    };
                    return erp;
                }
                        

            }
            catch (Exception e)
            {
                erp = new Rootobject_usp_QUICK_API_del_photo
                {
                    ResultData = new Resultdata_usp_QUICK_API_del_photo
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
