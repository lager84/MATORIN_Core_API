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

namespace MATORIN_Core_API.Controllers.New_prof_comment_request_add.V2
{
    [ApiVersion("2")]
    [ApiExplorerSettings(GroupName = "v2")]
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class New_prof_comment_request_addController : Controller
    {
        private readonly KvorumContext _context;
        private readonly ILogger _logger;

        public New_prof_comment_request_addController(ILogger<New_prof_comment_request_addController> logger, KvorumContext context)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Добавление комментария.
        /// </summary>
        /// <remarks>
        /// Тестовый запрос:
        ///
        ///     POST /New_prof_comment_request_add
        ///     
        /// {
        /// "AUTHOR":"Кротова Ольга Васильевна" ,
        /// "Comment":"Тест10",
        /// "lg":"937" , -id логина
        /// "rq":"75890" -id заявки
        /// }
        /// 
        /// </remarks>

        // POST api/<controller>
        [HttpPost]
        public async Task<ActionResult<Rootobject_New_prof_comment_request_add>> Post_add_request_prof([FromBody] Params_Rootobject_New_prof_comment_request_add param)
        {

            Rootobject_New_prof_comment_request_add arp = new Rootobject_New_prof_comment_request_add();
           




            try
            {
                if (param.Comment == "" || param.Comment == null)
                {
                    arp = new Rootobject_New_prof_comment_request_add
                    {
                        ResultData = new Resultdata_New_prof_comment_request_add
                        {
                            Result = "Fail",
                            ErrNo = "200.2",
                            ErrMsg = "Ошибка нельзя отправить пустой коментарий ",
                            ID = "-1",

                        }
                    };
                    return arp;
                }
                var Comment = await _context.sntComment.FromSqlRaw("sntComment {0}, {1}, {2}, {3}, {4}, {5}, {6}",param.rq, param.Comment, param.AUTHOR, param.REQ_GUID, null, null, param.lg).AsNoTracking().ToListAsync();
                var Log_Comment = await _context.insert_HISTORY_LOG.FromSqlRaw("insert_HISTORY_LOG {0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}, {8}, {9}, {10}, {11}, {12}, {13}, {14}", param.rq, param.lg, "ПРОФ Мобильное приложение", "Коментарий", null, null, "1", param.Comment, null, null, null, null, null, null, null).AsNoTracking().ToListAsync();


                if (Comment.Count == 0 || Log_Comment.Count == 0)
                {
                    arp = new Rootobject_New_prof_comment_request_add
                    {
                        ResultData = new Resultdata_New_prof_comment_request_add
                        {
                            Result = "Fail",
                            ErrNo = "200.2",
                            ErrMsg = "Ошибка отправки заявки ПРОФ",
                            ID = "-1",

                        }
                    };
                    return arp;
                }

                arp = new Rootobject_New_prof_comment_request_add
                {
                    ResultData = new Resultdata_New_prof_comment_request_add
                    {
                        Result = "Success",
                        ErrNo = "0",
                        ID = Comment[0].REQ_GUID,
                        ErrMsg = "Ваш комментарий для заявки ID " + Comment[0].REQ_GUID + " успешно отправлен."
                    }
                };

                return arp;
            
      
            }
            catch (Exception e)
            {

                arp = new Rootobject_New_prof_comment_request_add
                {
                    ResultData = new Resultdata_New_prof_comment_request_add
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
