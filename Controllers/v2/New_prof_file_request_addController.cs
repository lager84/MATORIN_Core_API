using System;
using System.Collections;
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

namespace MATORIN_Core_API.Controllers.New_prof_file_request_add.V2
{
    [ApiVersion("2")]
    [ApiExplorerSettings(GroupName = "v2")]
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class New_prof_file_request_addController : Controller
    {
        private readonly KvorumContext _context;
        private readonly ILogger _logger;

        public New_prof_file_request_addController(ILogger<New_prof_file_request_addController> logger, KvorumContext context)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Добавление файлов.
        /// </summary>
        /// <remarks>
        /// Тестовый запрос:
        ///
        ///     POST /New_prof_file_request_add
        ///     
        /// {
        /// "AUTHOR":"Кротова Ольга Васильевна" ,
        /// "rq":"75890" -id заявки
        /// "imgs":"https://gkm.upravbot.ru//Files/0cb8b7e7-cb83-4a25-b9fe-87d97c60a0da.jpg"
        /// }
        /// 
        /// </remarks>

        // POST api/<controller>
        [HttpPost]
        public async Task<ActionResult<Rootobject_New_prof_file_request_add>> Post_add_request_prof([FromBody] Params_Rootobject_New_prof_file_request_add param)
        {

            Rootobject_New_prof_file_request_add arp = new Rootobject_New_prof_file_request_add();
            




            try
            {
                if (param.img == "" || param.img == null)
                {
                    arp = new Rootobject_New_prof_file_request_add
                    {
                        ResultData = new Resultdata_New_prof_file_request_add
                        {
                            Result = "Fail",
                            ErrNo = "200.2",
                            ErrMsg = "Ошибка нельзя отправить без файлов",
                            ID = "-1",

                        }
                    };
                    return arp;
                }
                var dbfile = await _context.SaveHFile.FromSqlRaw("SaveHFile {0}, {1}, {2}, {3}", param.rq, param.img, param.AUTHOR, param.REQ_GUID).AsNoTracking().ToListAsync();
                
                if(param.rq != null) {  
                var dbupdate = await _context.UpdateMobileRequest.FromSqlRaw("UpdateMobileRequest {0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}", param.rq, null, null, null, null, param.img, null, null).AsNoTracking().ToListAsync();
                }

                if (dbfile.Count == 0)
                {
                    arp = new Rootobject_New_prof_file_request_add
                    {
                        ResultData = new Resultdata_New_prof_file_request_add
                        {
                            Result = "Fail",
                            ErrNo = "200.2",
                            ErrMsg = "Ошибка отправки заявки ПРОФ",
                            ID = "-1",

                        }
                    };
                    return arp;
                }

                arp = new Rootobject_New_prof_file_request_add
                {
                    ResultData = new Resultdata_New_prof_file_request_add
                    {
                        Result = "Success",
                        ErrNo = "0",
                        ID = dbfile[0].REQ_GUID,
                        ErrMsg = "Ваш комментарий для заявки ID " + dbfile[0].REQ_GUID + " успешно отправлен."
                    }
                };

                return arp;
            
      
            }
            catch (Exception e)
            {

                arp = new Rootobject_New_prof_file_request_add
                {
                    ResultData = new Resultdata_New_prof_file_request_add
                    {
                        Result = "Fail",
                        ErrNo = "666",
                        ErrMsg = e.Message
                    }
                };
                return arp;
            }
        }

      
    }
}
