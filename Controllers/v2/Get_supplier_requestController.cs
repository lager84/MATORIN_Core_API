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

namespace MATORIN_Core_API.Controllers.GA2.V2
{
    [ApiVersion("2")]
    [ApiExplorerSettings(GroupName = "v2")]
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class Get_supplier_requestController : Controller
    {

        private readonly TestDBContext _context;
        private readonly ILogger _logger;



        public Get_supplier_requestController(ILogger<Get_supplier_requestController> logger,TestDBContext context )
        {
            _context = context;

            _logger = logger;

        }





        ///<summary>
        ///Заявка из магазина, отражается в разделе истории заявок.
        ///</summary>
        /// <remarks>
        /// 
        /// {
        /// 
        /// 
        /// "GUID":"b56c7129-1d4a-4b8a-95cc-8cf926c3b447"
        /// 
        /// 
        /// }
        /// 
        /// </remarks>
        [HttpPost]
        public async Task<ActionResult<Rootobject_GET_REQUEST>> Post_Get_supplier_request([FromBody] usp_QUICK_API_GET_REQUEST_param param)
        {

            // Пример Логирования какое хочешь
            //  _logger.LogInformation($"{Request.Scheme} , {Request.GetDisplayUrl().ToString()}, {param.login}, {param.pass}, {param.device_id}"); _logger.LogTrace($"{Request.Scheme} , {Request.GetDisplayUrl().ToString()}, {param.login}, {param.pass}, {param.device_id}");




            Rootobject_GET_REQUEST lrq = new Rootobject_GET_REQUEST();
            List<Resultdata_GET_REQUEST> olist = new List<Resultdata_GET_REQUEST>();
            List<MP_Service_Image> ilist = new List<MP_Service_Image>();

            try {

                var db = await _context.usp_QUICK_API_GET_REQUEST.FromSqlRaw("usp_QUICK_API_GET_REQUEST {0}", param.GUID ).ToListAsync();

                if (db.Count == 0)
                {
                    lrq = new Rootobject_GET_REQUEST
                    {
                        ResultData = new ResultData_GET_REQUEST { 
                            Result = "Fail",
                            ErrNo = "300.1",
                            ErrMsg = "Отсутствует информация по данной заявке."
                        }

                    };

                    return lrq;
                }
                   


                    foreach (var i in db)
                {

                    var idb = await _context.sp_QUICK_API_get_mp_service_images.FromSqlRaw("sp_QUICK_API_get_mp_service_images {0}", i.SERVICE_GUID).ToListAsync();

                    foreach (var im in idb)
                    {
                        ilist.Add( new MP_Service_Image
                        {
                            ID = im.ID,
                            DESCRIPTION = im.DESCRIPTION,
                            IMAGE = im.IMAGE,
                            IMAGE_THUMB = im.IMAGE_THUMB,
                            SRV_GUID = im.SRV_GUID
                        }
                            );
                    }

                    olist.Add(new Resultdata_GET_REQUEST
                    {

                    SERVICE_NAME = i.SERVICE_NAME,
                    SERVICE_UNIT = i.SERVICE_UNIT,
                    SERVICE_NOTES = i.SERVICE_NOTES,
                    SERVICE_COST = i.SERVICE_COST,
                    SERVICE_COMMENT = i.SERVICE_COMMENT,
                    SERVICE_GUID = i.SERVICE_GUID,
                    SERVICE_ICON = i.SERVICE_ICON,
                    SERVICE_COUNT = i.SERVICE_COUNT,
                    CHILDS = i.CHILDS.ToString(),
                    IMAGES = ilist.ToArray(),
                    SERVICE_CUSTOM = i.SERVICE_CUSTOM,
                    SERVICE_END_COST = i.SERVICE_END_COST,
                    SERVICE_GROUP_GUID = i.SERVICE_GROUP_GUID,
                    SERVICE_GROUP_NAME = i.SERVICE_GROUP_NAME,
                    SERVICE_PERCENT = i.SERVICE_PERCENT,
                    SERVICE_SHOP_ID = i.SERVICE_SHOP_ID

                });

                    ilist.Clear();

                    lrq = new Rootobject_GET_REQUEST
                    {
                        ResultData = new ResultData_GET_REQUEST
                        {
                            Result = "Success",
                            ErrNo = "0",
                            ErrMsg = "OK",
                            SUPPSERVICES = olist.ToArray(),
                            ID = i.ID.ToString(),
                            tokenID = i.TOKENID,
                            login = i.LOGIN,
                            STATUS = i.STATUS,
                            AUTHOR = i.AUTHOR,
                            OBJECT = i.OBJECT,
                            OBJECT_ID = i.OBJECT_ID,
                            SYS_NALOG = i.SYS_NALOG,
                            STAV_NALOG = i.STAV_NALOG,
                            APPLE_PAY_SHOPID = "", 
                            ROOM = i.ROOM,
                            CLIENT = i.CLIENT,
                            PHONE_NUMBER = i.PHONE_NUMBER,
                            COMMENT = i.COMMENT,
                            COMMENTS = i.COMMENTS,
                            FILES = i.FILES,
                            PAYMENT_SUMM = i.PAYMENT_SUMM,
                            PAYED = i.PAYED,
                            SUPPLIER = i.SUPPLIER,
                            SUPPLIER_GUID = i.SUPPLIER_GUID,
                            SUPPLIER_ICON = i.SUPPLIER_ICON,
                            SHOP_ID = i.SHOP_ID,
                            STATUS_NAME = i.STATUS_NAME,
                            GUID = i.GUID,
                            CUSTOM = i.CRDATE.ToString(),
                            WORKDATE = i.WORKDATE.ToString(),
                            WORKBEGIN = i.WORKBEGIN.ToString(),
                            WORKEND = i.WORKEND.ToString()


                        }
                        
                        

                    };
                }

                return lrq;
                
            }
            catch(Exception e)
            {

                lrq = new Rootobject_GET_REQUEST
                {
                    ResultData = new ResultData_GET_REQUEST { 
                   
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
