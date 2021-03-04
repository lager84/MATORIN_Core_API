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
    public class Get_mp_servicesController : Controller
    {

        private readonly TestDBContext _context;
        private readonly ILogger _logger;



        public Get_mp_servicesController(ILogger<Get_mp_servicesController> logger,TestDBContext context )
        {
            _context = context;

            _logger = logger;

        }





        ///<summary>
        ///Товары / услуги предоставляемые поставщиком.
        ///</summary>
        /// <remarks>
        /// 
        /// {
        /// 
        /// "supplier_guid":"33B8494F-B46A-4F00-AA6F-9FFB0BCE8A6E",
        /// "supplier_services_group_id":"11829",
        /// "tokenID":"E7299074-8D0D-6E9F-4325-83940021C70A" 
        /// 
        /// }
        /// 
        /// </remarks>
    [HttpPost]
        public async Task<ActionResult<Rootobject_sp_QUICK_API_get_mp_services>> Post_Get_mp_services([FromBody] sp_QUICK_API_get_mp_services_param param)
        {

            // Пример Логирования какое хочешь
            //  _logger.LogInformation($"{Request.Scheme} , {Request.GetDisplayUrl().ToString()}, {param.login}, {param.pass}, {param.device_id}"); _logger.LogTrace($"{Request.Scheme} , {Request.GetDisplayUrl().ToString()}, {param.login}, {param.pass}, {param.device_id}");




            Rootobject_sp_QUICK_API_get_mp_services lrq = new Rootobject_sp_QUICK_API_get_mp_services();
            List<Resultdata_sp_QUICK_API_get_mp_services> olist = new List<Resultdata_sp_QUICK_API_get_mp_services>();
            List<Services_image> ilist = new List<Services_image>();

            try {

                var db = await _context.sp_QUICK_API_get_mp_services.FromSqlRaw("sp_QUICK_API_get_mp_services {0}, {1}, {2}, {3}", param.tokenID, param.supplier_guid, param.service_guid, param.supplier_services_group_id ).ToListAsync();

                if (db.Count == 0)
                {
                    lrq = new Rootobject_sp_QUICK_API_get_mp_services
                    {
                        ResultData = new ResultData_get_mp_services { 
                            Result = "Fail",
                            ErrNo = "500.23",
                            ErrMsg = "Отсутствуют услуги/товары для Вашего дома. Обратитесь к управляющему."
                        }

                    };

                    return lrq;
                }
                   


                    foreach (var i in db)
                {

                    var idb = await _context.sp_QUICK_API_get_mp_service_images.FromSqlRaw("sp_QUICK_API_get_mp_service_images {0}", i.SERVICE_GUID).ToListAsync();

                    foreach (var im in idb)
                    {
                        ilist.Add( new Services_image
                        {
                            ID = im.ID,
                            DESCRIPTION = im.DESCRIPTION,
                            IMAGE = im.IMAGE,
                            IMAGE_THUMB = im.IMAGE_THUMB,
                            SRV_GUID = im.SRV_GUID
                        }
                            );
                    }

                    olist.Add(new Resultdata_sp_QUICK_API_get_mp_services
                    {

                    SERVICE_NAME = i.SERVICE_NAME,
                    SERVICE_UNIT = i.SERVICE_UNIT,
                    SERVICE_NOTES = i.SERVICE_NOTES,
                    SERVICE_COST = i.SERVICE_COST,
                    IS_DELETED = i.IS_DELETED.ToString(),
                    SERVICE_GUID = i.SERVICE_GUID,
                    SERVICE_ICON = i.SERVICE_ICON,
                    SERVICE_SORT_ORDER = i.SERVICE_SORT_ORDER.ToString(),
                    CHILDS = i.CHILDS.ToString(),
                    IMAGES = ilist.ToArray()

                });

                    ilist.Clear();

                    lrq = new Rootobject_sp_QUICK_API_get_mp_services
                    {
                        ResultData = new ResultData_get_mp_services
                        {
                            Result = "Success",
                            ErrNo = "0",
                            ErrMsg = "OK",
                            SERVICES = olist.ToArray(),
                        }
                        
                        

                    };
                }

                return lrq;
                
            }
            catch(Exception e)
            {

                lrq = new Rootobject_sp_QUICK_API_get_mp_services
                {
                    ResultData = new ResultData_get_mp_services { 
                   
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
