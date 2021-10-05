using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MATORIN_Core_API.Models.V2;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MATORIN_Core_API.Controllers.Get_profrequest_list.V2
{
    [ApiVersion("2")]
    [ApiExplorerSettings(GroupName = "v2")]
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class Get_profrequest_listController : Controller
    {
        private readonly Models.TestDBContext _context;
        private readonly ILogger<Get_profrequest_listController> _logger;


        public Get_profrequest_listController(Models.TestDBContext context)
        {
          // _logger = logger;
           // _logger.LogDebug(1, "NLog добавлен Get_profrequest_listController");

            _context = context;
           
        }

        /// <summary>
        /// Получить список заявок.
        /// </summary>
        /// <remarks>
        /// Тестовый запрос:
        ///
        ///     POST /Get_profrequest_list
        ///     
        /// {
        /// 
        /// "tokenID":"76A093B4-30B6-4C22-8193-637BA406C73C",
        /// 
        /// 
        /// "STATUS_ID":"3", //Не обязательный
        /// 
        /// }
        /// 
        /// В поле FILES обязательно массив такого типа http://31.3.22.233/Files/87F0C268-5FCA-44BA-8873-13FD9276C871/5265b5f4-e831-4652-a3cf-f3fbfc466b72.jpeg;http://31.3.22.233/Files/87F0C268-5FCA-44BA-8873-13FD9276C871/5265b5f4-e831-4652-a3cf-f3fbfc466b72_prev.jpeg|http://31.3.22.233/Files/76F0C268-5FCA-44BA-8873-13FD9276C871/5265b5f4-e831-4652-a3cf-f3fbfc466b72.jpeg;http://31.3.22.233/Files/76F0C268-5FCA-44BA-8873-13FD9276C871/5265b5f4-e831-4652-a3cf-f3fbfc466b72_prev.jpeg 
        /// 
        /// </remarks>
        // POST api/<controller>
        [HttpPost]
        public async Task<ActionResult<Rootobject_get_requests_prof>>Post_Get_profrequest_list([FromBody]Params_get_requests_prof param)
        {
           

            Rootobject_get_requests_prof grp = new Rootobject_get_requests_prof();
            List<REQUEST__get_requests_prof> lgrp = new List<REQUEST__get_requests_prof>();
            List<REQUEST_SERVICES_get_requests_prof> lgrps = new List<REQUEST_SERVICES_get_requests_prof>();
            List<REQUEST__get_suppreq_prof> lgrp2 = new List<REQUEST__get_suppreq_prof>();
            List<SUPPREQ_SERVICES_get_requests_prof> lgrps2 = new List<SUPPREQ_SERVICES_get_requests_prof>();
            try
            {



                


                var db = await _context.usp_QUICK_API_get_requests_prof_Result_v2.FromSqlRaw("usp_QUICK_API_get_requests_prof_v2 {0},{1}", param.tokenID, param.STATUS_ID).AsNoTracking().ToListAsync();
                var db2 = await _context.usp_QUICK_API_get_requests_master_suppreq_prof_Result.FromSqlRaw("usp_QUICK_API_get_requests_master_suppreq_prof {0},{1}", param.tokenID, param.STATUS_ID).AsNoTracking().ToListAsync();

                //_logger.LogInformation("Запрос");


                if (db.Count == 0 && db2.Count == 0)
                {
                    grp = new Rootobject_get_requests_prof
                    { ResultData = new Resultdata_get_requests_prof
                    {
                        Result = "Fail",
                        ErrNo = "500.1",
                        ErrMsg = "Нет заявок для отображения",
                    }
                    };
                    return grp;
                }

                //Заявки из магазина
                foreach (var i in db2)
                {
                    var rs2 = await _context.sp_QUICK_API_get_prof_services_by_master_suppreq_request_Result.FromSqlRaw("sp_QUICK_API_get_prof_services_by_master_suppreq_request {0}", i.ID).AsNoTracking().ToListAsync();

                   /* //Добавляем массив файлов

                    List<Files_url> fu = new List<Files_url>();
                    //string f = "";
                    //string p = "";



                    if (i.FILES.Length > 0 && i.FILES.Contains("prev") && i.FILES.Contains(";"))
                    {
                        string[] farr1 = i.FILES.Split("|");

                        foreach (var it in farr1)
                        {
                            string[] farr2 = it.Split(";");


                            fu.Add(new Files_url
                            {
                                URL_FILES = farr2[0],
                                PREVIEW = farr2[1]

                            });

                        }



                    }*/

                    foreach (var s in rs2)
                    {
                        lgrps2.Add(
                        new SUPPREQ_SERVICES_get_requests_prof
                        {
                            MASTER_GUID = s.MASTER_GUID,
                            MASTER_ID = s.MASTER_ID,
                            ID = s.ID,
                            DATESTAMP = s.DATESTAMP.ToString(),
                            SERVICE_COMMENT = s.SERVICE_COMMENT,
                            SERVICE_COST = s.SERVICE_COST,
                            SERVICE_COUNT =s.SERVICE_COUNT,
                            SERVICE_CUSTOM =s.SERVICE_CUSTOM,
                            SERVICE_END_COST = s.SERVICE_END_COST,
                            SERVICE_GUID = s.SERVICE_GUID,
                            SERVICE_NAME = s.SERVICE_NAME,
                            SERVICE_PERCENT = s.SERVICE_PERCENT,
                            SERVICE_SHOP_ID =s.SERVICE_SHOP_ID


                        }

                          );
                    }

                    lgrp2.Add(new REQUEST__get_suppreq_prof
                    {
                        ID = i.ID,
                        AUTHOR = i.AUTHOR,
                        CLICK_DISP = i.CLICK_DISP,
                        CLICK_MANAGER = i.CLICK_MANAGER,
                        CLICK_RESP = i.CLICK_RESP,
                        CLICK_SUPERDISP = i.CLICK_SUPERDISP,
                        CLICK_SUPPDISP = i.CLICK_SUPPDISP,
                        CLIENT = i.CLIENT,
                        COMMENT = i.COMMENT,
                        COMMENTS = i.COMMENT,
                        CRDATE = i.CRDATE,
                        CUSTOM = i.CUSTOM,
                        FILES = i.FILES,
                        GUID  = i.GUID,
                        ICON = i.ICON,
                        LOGIN = i.LOGIN,
                        MOBILE_NUMBER  = i.MOBILE_NUMBER,
                        OBJECT = i.OBJECT,
                        OBJECT_ID = i.OBJECT_ID,
                        Entrance_Tex = i.Entrance_Tex,
                        Floor_Tex = i.Floor_Tex,
                        OBJECT_NAME = i.OBJECT_NAME,
                        PAYED = i.PAYED,
                        PAYMENT_SUMM = i.PAYMENT_SUMM,
                        PHONE_NUMBER = i.PHONE_NUMBER,
                        REQUEST_TYPE = i.REQUEST_TYPE,
                        RESPONSIBLE_ID = i.RESPONSIBLE_ID,
                        ROOM = i.ROOM,
                        SPECIALIST_ID = i.SPECIALIST_ID,
                        STATUS = i.STATUS,
                        STATUS_ID = i.STATUS_ID,
                        SUPPLIER = i.SUPPLIER,
                        SUPPLIER_GUID = i.SUPPLIER_GUID,
                        SUPPREQUEST_SERVICES = lgrps2.ToArray(),
                        TOKENID = i.TOKENID,
                        WORKBEGIN = i.WORKBEGIN.ToString(),
                        WORKDATE = i.WORKDATE.ToString(),
                        WORKEND = i.WORKEND.ToString(),
                        TYPE = "Магазин",
                        TYPE_ID = "2",
                        DESCRIPTION = i.DESCRIPTION,
                        H_COMMNET_FILE_END = i.H_COMMNET_FILE_END,
                        REQUEST_COMMENT_END = i.REQUEST_COMMENT_END




    }

                        );

                    lgrps2.Clear();
                }
                


                //Бесплатные заявки
                foreach (var i in db)
                {
                    var rs = await _context.sp_QUICK_API_get_prof_services_by_request_Result.FromSqlRaw("sp_QUICK_API_get_prof_services_by_request {0}", i.REQUEST_ID).AsNoTracking().ToListAsync();

                    //Добавляем массив файлов

                    List<Files_url> fu = new List<Files_url>();
                    //string f = "";
                    //string p = "";
                    

                    
                    if (i.FILES.Length > 0 && i.FILES.Contains("prev") && i.FILES.Contains(";"))
                    {
                       string[] farr1 =  i.FILES.Split("|");
                        
                        foreach(var it in  farr1)
                        {
                            string[] farr2 = it.Split(";");
                            
                            
                                fu.Add(new Files_url
                                {
                                    URL_FILES = farr2[0] ,
                                    PREVIEW = farr2[1]

                                });
                            
                        }

                          

                    }

                    foreach (var s in rs){ 
                    lgrps.Add(
                    new REQUEST_SERVICES_get_requests_prof
                    {
                        COST = s.COST,
                        P_SERVICE_ID = s.P_SERVICE_ID.ToString(),
                        QUANTITY = s.QUANTITY.ToString(),
                        SERVICE_COST = s.SERVICE_COST.ToString(),
                        SERVICE_GROUP = s.SERVICE_GROUP,
                        SERVICE_GUID = s.SERVICE_GUID.ToString(),
                        SERVICE_ICON = s.SERVICE_ICON,
                        SERVICE_NAME = s.SERVICE_NAME,
                        SERVICE_NOTES = s.SERVICE_NOTES,
                        SERVICE_PROJECT = s.SERVICE_PROJECT,
                        SERVICE_SUPPLIER = s.SERVICE_SUPPLIER,
                        SERVICE_UNIT = s.SERVICE_UNIT,
                        SUPPLIER_GUID =s.SUPPLIER_GUID.ToString()
                        
                        
                       
                    }
                    
                      );
                    }

                    lgrp.Add(new REQUEST__get_requests_prof
                    {
                        ADRESS = i.ADRESS,
                        ACCEPTABLE_DATETIME = i.ACCEPTABLE_DATETIME.ToString(),
                        ATRIBUTE = i.ATRIBUTE,
                        CLIENT_ID = i.CLIENT_ID.ToString(),
                        COMFORDATE = i.COMFORDATE.ToString(),
                        COM_TIME_FROM = i.COM_TIME_FROM.ToString(),
                        COM_TIME_TO = i.COM_TIME_TO.ToString(),
                        CR_DATE =i.CR_DATE.ToString(),
                        DATESTAMP = i.DATESTAMP.ToString(),
                        DATETIME_TOWORK = i.DATETIME_TOWORK.ToString(),
                        DELIVERY_TYPE_ID = i.DELIVERY_TYPE_ID.ToString(),
                        DESC_FILES_STATUS = i.DESC_FILES_STATUS,
                        DESC_TEXT_STATUS = i.DESC_TEXT_STATUS,
                        DOC_ID = i.DOC_ID.ToString(),
                        DONE_DATE = i.DONE_DATE.ToString(),
                        EMERGENCY_TREATMENT = i.EMERGENCY_TREATMENT.ToString(),
                        ENTRANCE = i.ENTRANCE,
                        FILES = i.FILES,
                        FILES_ARR = fu.ToArray(),//i.FILES.Split(';'),
                        FLOOR = i.FLOOR,
                        INDIVIDUAL_ID = i.INDIVIDUAL_ID.ToString(),
                        INDIVIDUAL_NAME = i.INDIVIDUAL_NAME,
                        LOG_IN_ID = i.LOG_IN_ID.ToString(),
                        MOBILE_NUMBER = i.MOBILE_NUMBER,
                        NUMBER = i.NUMBER,
                        OBJECT_ADRESS = i.OBJECT_ADRESS,
                        OBJECT_ID = i.OBJECT_ID.ToString(),
                        OK_DATE =i.OK_DATE.ToString(),
                        OK_TIME_E =i.OK_TIME_E.ToString(),
                        OK_TIME_S = i.OK_TIME_S.ToString(),
                        PAYMENT = i.PAYMENT,
                        PAY_GUID = i.pay_guid,
                        PHONE_NUMBER = i.PHONE_NUMBER,
                        PLAN_END_DATE =i.PLAN_END_DATE.ToString(),
                        PLAN_END_TIME = i.PLAN_END_TIME.ToString(),
                        PROF_PLAN_END_DATE =i.PROF_PLAN_END_DATE.ToString(),
                        PROF_PLAN_END_TIME = i.PROF_PLAN_END_TIME.ToString(),
                        PROF_DATE_TOWORK = i.PROF_DATE_TOWORK.ToString(),
                        PROF_TIME_TOWORK =i.PROF_TIME_TOWORK.ToString(),
                        PROF_END_DATE = i.PROF_END_DATE.ToString(),
                        PROF_END_TIME = i.PROF_END_TIME.ToString(),
                        RATING_COMMENT = i.RATING_COMMENT,
                        REQUEST_DONE_TIME = i.REQUEST_DONE_TIME.ToString(),
                        REQUEST_ID = i.REQUEST_ID.ToString(),
                        REQUEST_ROLE = i.REQUEST_ROLE,
                        REQUEST_SERVICES = lgrps.ToArray(),
                        REQUEST_TEXT = i.REQUEST_TEXT,
                        RESPONSIBLE_ID = i.RESPONSIBLE_ID.ToString(),
                        ROOM_COUNT = i.ROOM_COUNT.ToString(),
                        ROOM_GUID =i.ROOM_GUID,
                        ROOM_ID = i.ROOM_ID.ToString(),
                        ROOM_NUMBER = i.ROOM_NUMBER,
                        ROOM_T = i.ROOM_T.ToString(),
                        ROOM_TYPE = i.ROOM_TYPE,
                        ROOM_TYPE_ID = i.ROOM_TYPE_ID.ToString(),
                        R_CANCEL_COMMENT = i.R_CANCEL_COMMENT,
                        R_NUMBER = i.R_NUMBER.ToString(),
                        SERVICE_GROUP_ID = i.SERVICE_GROUP_ID.ToString(),
                        SERVICE_QUANTITY = i.SERVICE_QUANTITY.ToString(),
                        SLA = i.SLA,
                        SPECIALIS_ID = i.SPECIALIS_ID.ToString(),
                        STATUS =i.STATUS,
                        STATUS_ID = i.STATUS_ID.ToString(),
                        TOTAL_COST =i.TOTAL_COST,
                        VALUATION_ID =i.VALUATION_ID.ToString(),
                        WORKING_TIME = i.WORKING_TIME.ToString(),
                        REQUEST_COMMENT = i.REQUEST_COMMENT,                     
                        COMMENT_DATETIME = i.COMMENT_DATETIME.ToString(),
                        TYPE = "ТО",
                        TYPE_ID = "1"


                    }

                       );
                    
                    lgrps.Clear();
                    
                }

                grp = new Rootobject_get_requests_prof
                {
                    ResultData = new Resultdata_get_requests_prof
                    {
                        Result = "Success",
                        ErrNo = "0",
                        ErrMsg = "OK",
                        REQUESTS = lgrp.ToArray(),
                        SUPPREQUESTS = lgrp2.ToArray(),
                    }
                };

                return grp;
                
            }
            catch (Exception e)
            {
                grp = new Rootobject_get_requests_prof
                { ResultData = new Resultdata_get_requests_prof
                {
                    Result = "Fail",
                    ErrNo = "666",
                    ErrMsg = e.Message
                }
                };
                return grp;
            }
                
                

            }
        }

    }

