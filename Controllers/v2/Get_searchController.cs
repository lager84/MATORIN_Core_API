using MATORIN_Core_API.Models;
using MATORIN_Core_API.Models.v2;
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
    //[Authorize(Policy = "ApiScope")] Ключ trr = 125800
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class Get_searchController : Controller
    {

        private readonly TestDBContext _context;
       



        public Get_searchController(TestDBContext context )
        {
            _context = context;

           

        }


        ///<summary>
        ///Поиск по услугам
        ///</summary>
        /// <remarks>
        /// 
        /// {
        /// 
        /// "search":"тариф",
        /// "tokenID":"E7299074-8D0D-6E9F-4325-83940021C70A",
        ///
        /// }
        /// 
        /// </remarks>
        [HttpPost]
        public async Task<ActionResult<Rootobject<RD_get_search>>> Post_Get_search([FromBody] sp_QUICK_API_get_search_param param)
        {


            Rootobject<RD_get_search> lrq = new Rootobject<RD_get_search>();       


            List<Resultdata_sp_QUICK_API_search> Resultdata_search = new List<Resultdata_sp_QUICK_API_search>();
          

            try
            {

                var db = await _context.sp_QUICK_API_get_search.FromSqlRaw("sp_QUICK_API_get_search {0} , {1}", param.search, param.tokenID).ToListAsync();

                if (db.Count == 0)
                {
                    lrq.ResultData = new RD_get_search("Поиск не дал результатов.", "500.1", ErrMsg.Fail, null);

                    return lrq;
                }

                



                foreach (var i in db)
                {


                    Resultdata_search.Add(new Resultdata_sp_QUICK_API_search
                        {
                           id = i.id.ToString(),
                           parent_id = i.parent_id.ToString(),
                           DataTimeStamp = i.DataTimeStamp.ToString(),
                           DIRECTION_GUID = i.DIRECTION_GUID,
                           IS_DELETED = i.IS_DELETED.ToString(),
                           ProjectId = i.ProjectId.ToString(),
                           RESP_GROUP_ID = i.RESP_GROUP_ID,
                           SERVICE_COST = i.SERVICE_COST.ToString(),
                           SERVICE_GROUP = i.SERVICE_GROUP,
                           SERVICE_GUID = i.SERVICE_GUID,
                           SERVICE_ICON = i.SERVICE_ICON,
                           SERVICE_NAME = i.SERVICE_NAME,
                           SERVICE_NOTES = i.SERVICE_NOTES,
                           SERVICE_PROJECT = i.SERVICE_PROJECT,
                           SERVICE_SORT_ORDER = i.SERVICE_SORT_ORDER.ToString(),
                           SERVICE_SUPPLIER = i.SERVICE_SUPPLIER,
                           SERVICE_UNIT = i.SERVICE_UNIT,
                           SupplierServicesForClient = i.SupplierServicesForClient.ToString(),
                           SUPPLIER_GUID = i.SUPPLIER_GUID
                        });


                 }


                

                lrq.ResultData = new RD_get_search("OK", "0", ErrMsg.Success, Resultdata_search.ToArray());

           

                return lrq;

            }
            catch(Exception e)
            {

                lrq.ResultData = new RD_get_search(e.Message, "666", ErrMsg.Fail, Resultdata_search.ToArray());
            
                return lrq;
            }

        }
    
    }
}
