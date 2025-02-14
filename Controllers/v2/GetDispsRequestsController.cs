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

namespace MATORIN_Core_API.Controllers.GetDispsRequests.V2
{
    [ApiVersion("2")]
    [ApiExplorerSettings(GroupName = "v2")]
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class GetDispsRequestsController : Controller
    {

        private readonly KvorumContext _context;
        private readonly ILogger _logger;



        public GetDispsRequestsController(ILogger<GetDispsRequestsController> logger,KvorumContext context )
        {
            _context = context;

            _logger = logger;

        }





        ///<summary>
        ///Список заявок
        ///</summary>
        /// <remarks>
        ///
        /// {
        /// 
        /// "lg": "937",
        ///"role": "17",
        /// "all": 0
        /// 
        /// }
        /// 
        /// </remarks>
        [HttpPost]
        public async Task<ActionResult<GetRequests_by_Role_root>> Post_GetRequests_by_Role([FromBody] GetRequests_by_Role_param param)
        {

            GetRequests_by_Role_root lrq = new GetRequests_by_Role_root();
            List<GetRequests_by_Role_Result> olist = new List<GetRequests_by_Role_Result>();

            try {

                var db = await _context.GetRequests_by_Role_Result.FromSqlRaw("GetRequests_by_Role {0} , {1}, {2}", param.lg  , param.role , param.all).ToListAsync();

              
                   


                    foreach (var i in db)
                {
                    olist.Add(new GetRequests_by_Role_Result
                    {

                   ACCOUNT_NAME = i.ACCOUNT_NAME,
                   CLICK_DISP = i.CLICK_DISP,
                   CLICK_MANAGER = i.CLICK_MANAGER,
                   CLICK_RESP = i.CLICK_RESP,
                   CLICK_SUPERDISP = i.CLICK_SUPERDISP,
                   CLICK_SUPPDISP = i.CLICK_SUPPDISP,
                   CLIENT_ID = i.CLIENT_ID,
                   CR_DATE = i.CR_DATE,
                   DONE_DATE = i.DONE_DATE,
                   EMERGENCY_TREATMENT = i.EMERGENCY_TREATMENT,
                   FIRST_NAME = i.FIRST_NAME,
                   INDIVIDUAL_ID = i.INDIVIDUAL_ID,
                   LOG_IN_ID = i.LOG_IN_ID,
                  MOBILE_NUMBER = i.MOBILE_NUMBER,
                  OBJECT_ADRESS = i.MOBILE_NUMBER,
                  OBJECT_ID = i.OBJECT_ID,
                  PAYMENT = i.PAYMENT,
                  PLAN_END_DATE = i.PLAN_END_DATE,
                  REQUEST_COMMENT = i.REQUEST_COMMENT,
                  REQUEST_ID = i.REQUEST_ID,
                  REQUEST_TEXT = i.REQUEST_TEXT,
                  REQUEST_TYPE = i.REQUEST_TYPE,
                  RESPONSIBLE_ID = i.RESPONSIBLE_ID,
                  RESPONSIBLE_NAME = i.RESPONSIBLE_NAME,
                  ROOM_NUMBER = i.ROOM_NUMBER,
                  ROOM_TYPE = i.ROOM_TYPE,
                  ROOM_TYPE_ID = i.ROOM_TYPE_ID,
                  SPECIALIS_ID = i.SPECIALIS_ID,
                  STATUS = i.STATUS,
                  STATUS_ID = i.STATUS_ID


                });

                    lrq = new GetRequests_by_Role_root
                    {
                        
                            Result = "Success",
                            ErrNo = "0",
                            ErrMsg = "OK",  
                            REQUESTS = olist.ToArray(),
                        
                        
                        

                    };
                }

                return lrq;

            }
            catch(Exception e)
            {

                lrq = new GetRequests_by_Role_root
                {
                   
                   
                        Result = "Fail",
                        ErrNo = "666",
                        ErrMsg = e.Message,
                    
                };
                return lrq;
            }

        }
    
    }
}
