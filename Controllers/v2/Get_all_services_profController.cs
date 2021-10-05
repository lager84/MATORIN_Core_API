using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MATORIN_Core_API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MATORIN_Core_API.Controllers.Get_all_services_prof.V2
{
    [ApiVersion("2")]
    [ApiExplorerSettings(GroupName = "v2")]
    [Authorize]//[Authorize(Policy = "ApiScope")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class Get_all_services_profController : Controller
    {
        private readonly TestDBContext _context;

        public Get_all_services_profController(TestDBContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Получить список услуг.
        /// </summary>
        /// <remarks>
        /// Тестовый запрос:
        ///
        ///     POST /Get_all_services_prof
        ///     
        /// {
        /// 
        /// "tokenID":"76A093B4-30B6-4C22-8193-637BA406C73C",
        /// 
        /// 
        /// "LOTUS_GUID":"708FE989-71B1-FAB7-4325-7F18004498EB", 
        /// 
        /// "SERVICE_GUID":"3FAF4C11-0A4B-4104-AC61-D0B7620DD159" //Не обязательный 
        /// 
        /// }
        /// 
        /// </remarks>
        // POST api/<controller>
        [HttpPost]
        public async Task<ActionResult<Rootobject_get_mp_services_prof>> Post_Get_all_services_prof([FromBody]Params_get_mp_services_prof param)
        {
            Rootobject_get_mp_services_prof gmsp = new Rootobject_get_mp_services_prof();
            List<SERVICE_get_mp_services_prof> lgmsp = new List<SERVICE_get_mp_services_prof>();
            List<sp_QUICK_API_get_mp_service_images_Result> limage = new List<sp_QUICK_API_get_mp_service_images_Result>();
            try
            {
                var db = await _context.usp_QUICK_API_get_mp_services_prof_Result.FromSqlRaw("usp_QUICK_API_get_mp_services_prof {0},{1},{2},{3}", param.tokenID, param.LOTUS_GUID , param.SERVICE_GUID , param.SUPP_GUID).AsNoTracking().ToListAsync();

                if (db.Count == 0)
                {
                    gmsp = new Rootobject_get_mp_services_prof
                    {
                        ResultData = new Resultdata_get_mp_services_prof
                        {
                            Result = "Fail",
                            ErrNo = "500.23",
                            ErrMsg = "Отсутствуют услуги/товары для Вашего дома. Обратитесь к управляющему."

                        }
                    };
                    return gmsp;
                }
                foreach(var i in db)
                {

                    var rs = await _context.sp_QUICK_API_get_mp_service_images_Result.FromSqlRaw("sp_QUICK_API_get_mp_service_images {0}", i.SERVICE_GUID).AsNoTracking().ToListAsync();

                    foreach(var r in rs)
                    {
                        limage.Add(
                        
                            new sp_QUICK_API_get_mp_service_images_Result
                            {
                                DESCRIPTION = r.DESCRIPTION,
                                id = r.id,
                                IMAGE = r.IMAGE,
                                IMAGE_THUMB = r.IMAGE_THUMB,
                                SRV_GUID = r.SRV_GUID
                            }
                        
                            );
                    }


                    lgmsp.Add( new SERVICE_get_mp_services_prof
                    {
                        CHILDS = i.CHILDS.ToString(),
                        ID = i.id.ToString(),
                        PARENT_ID = i.parent_id.ToString(),
                        DIRECTION_GUID = i.DIRECTION_GUID.ToString(),
                        NAME = i.NAME,
                        SERVICE_COST = i.SERVICE_COST.ToString(),
                        SERVICE_GROUP = i.SERVICE_GROUP,
                        SERVICE_GUID = i.SERVICE_GUID.ToString(),
                        SERVICE_ICON =i.SERVICE_ICON,
                        SERVICE_NAME =i.SERVICE_NAME,
                        SERVICE_NOTES = i.SERVICE_NOTES,
                        SERVICE_SUPPLIER = i.SERVICE_SUPPLIER,
                        SERVICE_UNIT =i.SERVICE_UNIT,
                        SUPPLIER_GUID =i.SUPPLIER_GUID,
                        SUPPLIER_ICON = i.SUPPLIER_ICON,
                        IMAGES = limage.ToArray()
                        

                    }
                        );   

                    gmsp = new Rootobject_get_mp_services_prof
                    {
                        ResultData = new Resultdata_get_mp_services_prof
                        {
                            Result = "Success",
                            ErrNo = "0",
                            ErrMsg = "OK",
                            SERVICES = lgmsp.ToArray()
                        }
                    };
                    limage.Clear();
                }
                return gmsp;
                }
            catch (Exception e)
            {

                gmsp = new Rootobject_get_mp_services_prof
                {
                    ResultData = new Resultdata_get_mp_services_prof
                    {
                        Result = "Fail",
                        ErrNo = "666",
                        ErrMsg = e.Message
                    }
                };
                return gmsp;

            }

        }

     
    }
}
