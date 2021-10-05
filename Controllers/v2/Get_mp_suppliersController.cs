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
    public class Get_mp_suppliersController : Controller
    {

        private readonly TestDBContext _context;
        private readonly ILogger _logger;



        public Get_mp_suppliersController(ILogger<Get_mp_suppliersController> logger,TestDBContext context )
        {
            _context = context;

            _logger = logger;

        }





        ///<summary>
        ///Поставщики в магазине.
        ///</summary>
        /// <remarks>
        /// 
        /// {
        /// 
        /// "tokenid":"96ac803e-90ca-4cc5-8e49-658a6f8b3ba9",
        /// "direction":"401DC0F1-EC15-4E70-978C-BE8136351723"
        /// 
        /// }
        /// 
        /// </remarks>
        [HttpPost]
        public async Task<ActionResult<Rootobject_sp_QUICK_API_get_mp_suppliers>> Post_get_mp_suppliers([FromBody] sp_QUICK_API_get_mp_suppliers_param param)
        {

            // Пример Логирования какое хочешь
            //  _logger.LogInformation($"{Request.Scheme} , {Request.GetDisplayUrl().ToString()}, {param.login}, {param.pass}, {param.device_id}"); _logger.LogTrace($"{Request.Scheme} , {Request.GetDisplayUrl().ToString()}, {param.login}, {param.pass}, {param.device_id}");




            Rootobject_sp_QUICK_API_get_mp_suppliers lrq = new Rootobject_sp_QUICK_API_get_mp_suppliers();
            List<Resultdata_sp_QUICK_API_get_mp_suppliers> olist = new List<Resultdata_sp_QUICK_API_get_mp_suppliers>();

            try {

                var db = await _context.sp_QUICK_API_get_mp_suppliers.FromSqlRaw("sp_QUICK_API_get_mp_suppliers {0}, {1}", param.tokenID, param.direction).ToListAsync();

                if (db.Count == 0)
                {
                    lrq = new Rootobject_sp_QUICK_API_get_mp_suppliers
                    {
                        ResultData = new ResultData_get_mp_suppliers { 
                            Result = "Fail",
                            ErrNo = "500.22",
                            ErrMsg = "Отсутствуют поставщики для Вашего дома. Обратитесь к управляющему."
                        }

                    };

                    return lrq;
                }
                   


                    foreach (var i in db)
                {
                    olist.Add(new Resultdata_sp_QUICK_API_get_mp_suppliers
                    { 
                        
                    ID = i.ID.ToString(),
                    NAME = i.NAME,
                    GUID = i.GUID.ToString(),
                    ICON = i.ICON,
                    VISIBLE = i.VISIBLE.ToString(),
                    COMMENTS = i.COMMENTS,
                    SUPPLIER_SERVICES_GROUP_ID = i.SupplierServicesGroupId.ToString()

                });

                    lrq = new Rootobject_sp_QUICK_API_get_mp_suppliers
                    {
                        ResultData = new ResultData_get_mp_suppliers
                        {
                            Result = "Success",
                            ErrNo = "0",
                            ErrMsg = "OK",
                            SUPPLIERS = olist.ToArray(),
                        }
                        
                        

                    };
                }

                return lrq;

            }
            catch(Exception e)
            {

                lrq = new Rootobject_sp_QUICK_API_get_mp_suppliers
                {
                    ResultData = new ResultData_get_mp_suppliers { 
                   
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
