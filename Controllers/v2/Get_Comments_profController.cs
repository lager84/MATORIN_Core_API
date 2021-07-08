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

namespace MATORIN_Core_API.Controllers.Get_Comments_prof.V2
{
    [ApiVersion("2")]
    [ApiExplorerSettings(GroupName = "v2")]
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class Get_Comments_profController : Controller
    {

        private readonly KvorumContext _context;
        private readonly ILogger _logger;



        public Get_Comments_profController(ILogger<Get_Comments_profController> logger,KvorumContext context )
        {
            _context = context;

            _logger = logger;

        }





        ///<summary>
        ///Коментарии к состоянию заявки.
        ///</summary>
        /// <remarks>
        /// {
        /// 
        /// "req_guid":"a7570004-2e43-46e2-9082-03073a661822" --для магазинных заявок
        /// 
        /// или
        /// 
        /// "rid":"5315"-- для ук заявки
        /// 
        /// }
        /// 
        /// </remarks>
        [HttpPost]
        public async Task<ActionResult<Rootobject_GetCommentsById>> Post_GetCommentsById([FromBody] GetCommentsById_param param)
        {






            Rootobject_GetCommentsById lrq = new Rootobject_GetCommentsById();
            List<Resultdata_GetCommentsById> olist = new List<Resultdata_GetCommentsById>();

            try {

                var db = await _context.GetCommentsById_Result.FromSqlRaw("GetCommentsById {0} , {1}", param.rid, param.req_guid).ToListAsync();

                if (db.Count == 0)
                {
                    lrq = new Rootobject_GetCommentsById
                    {
                        ResultData = new ResultData_GetCommentsById
                        { 
                            Result = "Fail",
                            ErrNo = "300.4",
                            ErrMsg = "Ошибка нет коментариев для этой заявки"
                        }

                    };

                    return lrq;
                }

                else {

                    foreach(var i in db)
                    {
                        olist.Add(new Resultdata_GetCommentsById
                        {
                            AUTHOR = i.AUTHOR,
                            COMMENT_DATETIME = i.COMMENT_DATETIME.ToString(),
                            COMMENT_FILE = i.COMMENT_FILE,
                            H_COMMNET_FILE = i.H_COMMNET_FILE,
                            REQUEST_COMMENT = i.REQUEST_COMMENT
                        }
                            );
                    }

                    lrq = new Rootobject_GetCommentsById
                    {
                        ResultData = new ResultData_GetCommentsById
                        {
                            Result = "Success",
                            ErrNo = "0",
                            ErrMsg = "OK",
                            Comments = olist.ToArray()


                        }



                    };
               

                return lrq;
                    
                }
            }
            catch(Exception e)
            {

                lrq = new Rootobject_GetCommentsById
                {
                    ResultData = new ResultData_GetCommentsById { 
                   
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
