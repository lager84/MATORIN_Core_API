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
using System.Linq;
using System.Text;
using System.Threading.Tasks;


// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MATORIN_Core_API.Controllers.Get_Comments_Img_for_Raport.V2
{
    [ApiVersion("2")]
    [ApiExplorerSettings(GroupName = "v2")]    
    [Route("api/v{version:apiVersion}/[controller]")]
    public class Get_Comments_Img_for_RaportController : Controller
    {

        private readonly KvorumContext _context;
        private readonly TestDBContext _test_context;
        private readonly ILogger _logger;



        public Get_Comments_Img_for_RaportController(ILogger<Get_Comments_Img_for_RaportController> logger,KvorumContext context, TestDBContext test_context)
        {
            _context = context;
            
            _test_context = test_context;

            _logger = logger;

        }





        ///<summary>
        ///Фото к отчёту.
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
        public async Task<ActionResult<Rootobject_Get_Comments_Img_for_Raport>> Post_Get_Comments_Img_for_Raport([FromQuery] Get_Comments_Img_for_Raport_param param)
        {


            Rootobject_Get_Comments_Img_for_Raport lrq = new Rootobject_Get_Comments_Img_for_Raport();
            List<string> imgArr = new List<string>();
            List<string> imgArrDone = new List<string>();
          

            try {

                if(param.req_guid != null) { 
                var hce = await _context.REQUEST_COMMENT.Where(c => c.REQ_GUID == param.req_guid && (c.H_COMMNET_FILE.Length > 0 || c.COMMENT_FILE.Length > 0)).Select(c => new { COMMENT_FILE = c.COMMENT_FILE , H_COMMNET_FILE = c.H_COMMNET_FILE.Trim(), is_vipol = c.is_vipol }).Distinct().AsNoTracking().ToListAsync();
                var rfile = await _test_context.MOBILE_MASTER_SUPPREQ.Where(c => c.GUID == param.req_guid).Select(c => new { FILES = c.FILES }).AsNoTracking().FirstOrDefaultAsync();

                   
                        if (rfile.FILES != null && rfile.FILES != " ")
                        {

                            if (rfile.FILES.Length > 0 && rfile.FILES.Contains("UNDEFINED") != true)
                            {
                            char[] delimiterChars = { ';', ',', '|' };
                            List<string> farr = rfile.FILES.Split(delimiterChars).ToList();
                            farr.RemoveAll(farr => farr.Contains("prev"));

                            foreach(var img in farr)
                            {
                                imgArr.Add(img);
                            }

                        }
                        }
                    

                    foreach (var i in hce)
                    {
                        if (i.is_vipol == true)
                        {
                            imgArrDone.Add(i.H_COMMNET_FILE);
                        }
                        else
                        {
                            if (i.H_COMMNET_FILE != null)
                            {
                                imgArr.Add(i.H_COMMNET_FILE);
                            }
                            if (i.COMMENT_FILE != null)
                            {
                                imgArr.Add(i.COMMENT_FILE);
                            }
                        }

                    }

                }
                else 
                { 
                var hce = await _context.REQUEST_COMMENT.Where(c => c.REQUEST_ID == param.rid && (c.H_COMMNET_FILE.Length > 0 || c.COMMENT_FILE.Length > 0 )).Select(c => new { COMMENT_FILE=c.COMMENT_FILE , H_COMMNET_FILE = c.H_COMMNET_FILE.Trim(), is_vipol = c.is_vipol }).Distinct().AsNoTracking().ToListAsync();
                    var rc = await _context.GetCommentFilesRaport.FromSqlRaw("GetCommentFilesRaport {0}", param.rid).AsNoTracking().ToListAsync();

                    if(rc.Count > 0)
                    {
                        foreach(var c in rc){

                            imgArr.Add(c.COMMENT_FILE);

                        }
                    }


                    if (hce.Count > 0)
                    {
                        foreach (var i in hce)
                        {
                            if (i.is_vipol == true)
                            {
                                imgArrDone.Add(i.H_COMMNET_FILE);
                            }
                            else
                            {
                                if (i.H_COMMNET_FILE != null)
                                {
                                    imgArr.Add(i.H_COMMNET_FILE);
                                }
                                if (i.COMMENT_FILE != null)
                                {
                                    imgArr.Add(i.COMMENT_FILE);
                                }
                            }

                        }
                    }
                }

                lrq = new Rootobject_Get_Comments_Img_for_Raport
                {
                    result = "ok",
                    imgArr = imgArr.Distinct().ToArray(),
                    imgArrDone = imgArrDone.Distinct().ToArray()
                };
                    

                return lrq;
                    
                
            }
            catch(Exception e)
            {

                lrq = new Rootobject_Get_Comments_Img_for_Raport
                {
                   result = "Error " + e.Message.ToString() 
                       
            
                };
                return lrq;
            }

        }
    
    }
}
