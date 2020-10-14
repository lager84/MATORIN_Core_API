using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MATORIN_Core_API.Models;
using MATORIN_Core_API.Models.V2;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MATORIN_Core_API.Controllers.v2
{
        [ApiVersion("2")]
        [ApiExplorerSettings(GroupName = "v2")]
        [Authorize]
        [Route("api/v{version:apiVersion}/[controller]")]

    public class Edit_suppreq_slaveController : Controller
    {
       

        private readonly TestDBContext _context;

        public Edit_suppreq_slaveController(TestDBContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Редактирование заявки магазина.
        /// </summary>
        /// <remarks>
        /// Тестовый запрос:
        ///
        ///     POST /Edit_suppreq_slave
        ///     
        /// {
        /// "supp_slave_edit_Request": [
        /// {
        /// "ID": "567",
        /// "GUID": "c4354771-3b85-4b67-ac45-9a7fe7ea7ae1",
        /// "SERVICE_GUID": "72120948-F5FE-4E28-8B5B-5DF88D0E2B63",
        ///  "SERVICE_NAME": " Cанитарно-технические работы ",
        ///  "SERVICE_COST": "",
        /// "SERVICE_COUNT": "1",
        /// "SERVICE_END_COST": "0.00",
        /// "SERVICE_PERCENT": "",
        /// "SERVICE_SHOP_ID": "",
        /// "SERVICE_COMMENT": null,
        /// "SERVICE_CUSTOM": null,
        /// "MASTER_GUID": "c4354771-3b85-4b67-ac45-9a7fe7ea7ae1",
        /// "MASTER_ID": "567"
        /// },
        /// {
        /// "ID": "567",
        /// "GUID": "c4354771-3b85-4b67-ac45-9a7fe7ea7ae1",
        /// "SERVICE_GUID": "A78334DA-853C-4960-B810-D1EA6D5CDE13",
        /// "SERVICE_NAME": " Акриловое выравнивание ",
        /// "SERVICE_COST": "",
        /// "SERVICE_COUNT": "0",
        /// "SERVICE_END_COST": "0.00",
        /// "SERVICE_PERCENT": "",
        /// "SERVICE_SHOP_ID": "",
        /// "SERVICE_COMMENT": null,
        /// "SERVICE_CUSTOM": null,
        /// "MASTER_GUID": "c4354771-3b85-4b67-ac45-9a7fe7ea7ae1",
        /// "MASTER_ID": "567"
        /// }
        /// ]
        /// }
        /// 
        /// 
        /// </remarks>
        // POST api/<controller>
        [HttpPost]
        public async Task<ActionResult<Rootobject_Edit_slave_suppreq>> Post_edit_slave_suppreq([FromBody]Params_Rootobject_Edit_slave_suppreq param)
        {
            Rootobject_Edit_slave_suppreq erp = new Rootobject_Edit_slave_suppreq();
            List<sp_QUICK_API_new_slave_suppreq_edit_Result> lerp = new List<sp_QUICK_API_new_slave_suppreq_edit_Result>();
            int scount = 0;



            try
            {
               

                if (param.supp_slave_edit_Request.Count() == 0)
                {
                    erp = new Rootobject_Edit_slave_suppreq
                    {
                        ResultData = new Resultdata_Edit_slave_suppreq
                        {
                            Result = "Fail",
                            ErrNo = "200.2",
                            ErrMsg = "Ошибка отправки заявки ПРОФ",
                            ID = "-1",
                            COUNT = "0",
                        }
                    };
                    return erp;
                }

                var ddb = await _context.sp_QUICK_API_Delete_Services_For_SupRequest.FromSqlRaw("sp_QUICK_API_Delete_Services_For_SupRequest {0}", param.supp_slave_edit_Request.First().MASTER_GUID).AsNoTracking().ToListAsync();

                foreach (var i in param.supp_slave_edit_Request)
                {
                    

                    lerp.Add(new sp_QUICK_API_new_slave_suppreq_edit_Result
                    {
                        ID = Convert.ToInt64(i.ID)
                    }) ;

                    
                        var db = await _context.sp_QUICK_API_new_slave_suppreq_edit_Result.FromSqlRaw("sp_QUICK_API_new_slave_suppreq_edit {0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10}", i.SERVICE_GUID, i.SERVICE_NAME,  i.SERVICE_COST, i.SERVICE_COUNT, i.SERVICE_END_COST, i.SERVICE_PERCENT, i.SERVICE_SHOP_ID, i.SERVICE_COMMENT, i.SERVICE_CUSTOM , i.MASTER_GUID, i.MASTER_ID).AsNoTracking().ToListAsync();
                        scount++;

                    erp = new Rootobject_Edit_slave_suppreq
                    {
                        ResultData = new Resultdata_Edit_slave_suppreq
                        {
                            Result = "Success",
                            ErrNo = "0",
                            ID = i.ID,
                            COUNT = scount.ToString(),
                            ErrMsg = "Ваша заявка № " + i.ID + " успешно отправлена."
                        }
                    };
                }
                return erp;
            }
            catch (Exception e)
            {

                erp = new Rootobject_Edit_slave_suppreq
                {
                    ResultData = new Resultdata_Edit_slave_suppreq
                    {
                        Result = "Fail",
                        ErrNo = "666",
                        ErrMsg = e.Message
                    }
                };
                return erp;
            }
        }

       
    }
}
