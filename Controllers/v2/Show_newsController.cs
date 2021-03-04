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

namespace MATORIN_Core_API.Controllers.Show_news.V2
{
    [ApiVersion("2")]
    [ApiExplorerSettings(GroupName = "v2")]
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class Show_newsController : Controller
    {

        private readonly TestDBContext _context;
        private readonly ILogger _logger;



        public Show_newsController(ILogger<Show_newsController> logger,TestDBContext context )
        {
            _context = context;

            _logger = logger;

        }





        ///<summary>
        ///Детализация новости.
        ///</summary>
        /// <remarks>
        /// 
        /// "ID":"96"
        /// 
        /// }
        /// 
        /// </remarks>
        [HttpPost]
        public async Task<ActionResult<Rootobject_show_news>> Post_show_news([FromBody] sp_QUICK_API_show_news__params param)
        {

            // Пример Логирования какое хочешь
            //  _logger.LogInformation($"{Request.Scheme} , {Request.GetDisplayUrl().ToString()}, {param.login}, {param.pass}, {param.device_id}"); _logger.LogTrace($"{Request.Scheme} , {Request.GetDisplayUrl().ToString()}, {param.login}, {param.pass}, {param.device_id}");




            Rootobject_show_news lrq = new Rootobject_show_news();
            //List<Resultdata_get_accounts_by_device> olist = new List<Resultdata_get_accounts_by_device>();

            try {

                var db = await _context.sp_QUICK_API_show_news_Result.FromSqlRaw("sp_QUICK_API_show_news {0}", param.ID).ToListAsync();

                if (db.Count == 0)
                {
                    lrq = new Rootobject_show_news
                    {
                        ResultData = new ResultData_show_news
                        { 
                            Result = "Fail",
                            ErrNo = "600.1",
                            ErrMsg = "Новость недоступна."
                        }

                    };

                    return lrq;
                }
                   


                    foreach (var i in db)
                {
                    

                    lrq = new Rootobject_show_news
                    {
                        ResultData = new ResultData_show_news
                        {
                     Result = "Success",
                     ErrNo = "0",
                     ErrMsg = "OK",
                     DETAIL_TEXT = i.DETAIL_TEXT ,
                     DETAIL_PICTURE = i.DETAIL_PICTURE ,
                     DETAIL_TEXT_TYPE = i.DETAIL_TEXT_TYPE ,
                     NAME = i.NAME ,
                     IMAGE = i.IMAGE ,
                     FILES = i.FILES ,
                     IS_IMPORTANT = i.IS_IMPORTANT.ToString() ,
                     TOP_ATTACHED = i.TOP_ATTACHED.ToString(),
                     FILE_NAME = i.FILE_NAME ,
                     AUTHOR = i.AUTHOR ,
                     DATE_CREATE = i.DATE_CREATE.ToString(),

                }
                        
                        

                    };
                }

                return lrq;

            }
            catch(Exception e)
            {

                lrq = new Rootobject_show_news
                {
                    ResultData = new ResultData_show_news { 
                   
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
