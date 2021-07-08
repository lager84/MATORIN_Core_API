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
    public class Update_profileController : Controller
    {
        private readonly TestDBContext _context;

        public Update_profileController(TestDBContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Обновление профиля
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
        public async Task<ActionResult<Rootobject_sp_QUICK_API_update_profile>> Post_Update_profile([FromBody] sp_QUICK_API_update_profile_param param)
        {
            Rootobject_sp_QUICK_API_update_profile erp = new Rootobject_sp_QUICK_API_update_profile();

            try
            {
                var db = await _context.sp_QUICK_API_update_profile_Result.FromSqlRaw("sp_QUICK_API_update_profile {0} , {1} , {2} , {3}", param.tokenID , param.phone , param.fio , param.email).AsNoTracking().ToListAsync();

            
                    erp = new Rootobject_sp_QUICK_API_update_profile
                    {
                        ResultData = new Resultdata_sp_QUICK_API_update_profile
                        {
                            Result = "Success",
                            ErrNo = "0",
                            ErrMsg = "Данные профиля сохранены!",

                        }
                    };

                    return erp;
                

                

            }
            catch (Exception e)
            {
                erp = new Rootobject_sp_QUICK_API_update_profile
                {
                    ResultData = new Resultdata_sp_QUICK_API_update_profile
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
