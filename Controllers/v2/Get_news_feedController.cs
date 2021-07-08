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

namespace MATORIN_Core_API.Controllers.Get_news_feed.V2
{
    [ApiVersion("2")]
    [ApiExplorerSettings(GroupName = "v2")]
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class Get_news_feedController : Controller
    {

        private readonly TestDBContext _context;
        private readonly ILogger _logger;



        public Get_news_feedController(ILogger<Get_news_feedController> logger,TestDBContext context )
        {
            _context = context;

            _logger = logger;

        }





        ///<summary>
        ///Получение новостей.
        ///</summary>
        /// <remarks>
        /// 
        /// "tokenid":"96ac803e-90ca-4cc5-8e49-658a6f8b3ba9"
        /// 
        /// }
        /// 
        /// </remarks>
        [HttpPost]
        public async Task<ActionResult<Rootobject_get_news_feed>>Post_Get_news_feed([FromBody] sp_QUICK_API_get_news_feed_params param)
        {

            // Пример Логирования какое хочешь
            //  _logger.LogInformation($"{Request.Scheme} , {Request.GetDisplayUrl().ToString()}, {param.login}, {param.pass}, {param.device_id}"); _logger.LogTrace($"{Request.Scheme} , {Request.GetDisplayUrl().ToString()}, {param.login}, {param.pass}, {param.device_id}");




            Rootobject_get_news_feed lrq = new Rootobject_get_news_feed();
            List<Resultdata_get_news_feed> olist = new List<Resultdata_get_news_feed>();

            try {

                

                var db = await _context.sp_QUICK_API_get_news_feed_Result.FromSqlRaw("sp_QUICK_API_get_news_feed {0}",  param.tokenID).ToListAsync();

                if (db.Count == 0)
                {
                    lrq = new Rootobject_get_news_feed
                    {
                        ResultData = new ResultData_get_news_feed { 
                            Result = "Fail",
                            ErrNo = "500.2",
                            ErrMsg = "Пустой список"
                        }

                    };

                    return lrq;
                }
                   


                    foreach (var i in db)
                {
                    olist.Add(new Resultdata_get_news_feed
                    {
                     ID = i.ID.ToString() ,
                     NAME = i.NAME ,
                     PREVIEW_TEXT = i.PREVIEW_TEXT ,
                     PREVIEW_PICTURE = i.PREVIEW_PICTURE ,
                     PREVIEW_TEXT_TYPE = i.PREVIEW_TEXT_TYPE ,
                     DATE_CREATE = i.DATE_CREATE.ToString(),
                     FILES = i.FILES ,
                     FILE_NAME = i.FILE_NAME ,
                     IS_IMPORTANT = i.IS_IMPORTANT.ToString(),
                     TOP_ATTACHED = i.TOP_ATTACHED.ToString(),
                     AUTHOR = i.AUTHOR ,

                });

                    lrq = new Rootobject_get_news_feed
                    {
                        ResultData = new ResultData_get_news_feed
                        {
                            Result = "Success",
                            ErrNo = "0",
                            ErrMsg = "OK",
                            IN100GRAM = i.IN100GRAM,
                            NEWS = olist.ToArray()
                        }
                        
                        

                    };
                }

                return lrq;

            }
            catch(Exception e)
            {

                lrq = new Rootobject_get_news_feed
                {
                    ResultData = new ResultData_get_news_feed{ 
                   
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
