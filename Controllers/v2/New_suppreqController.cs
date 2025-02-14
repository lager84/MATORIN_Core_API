using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MATORIN_Core_API.Models;
using MATORIN_Core_API.Models.V2;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using static MATORIN_Core_API.Models.V2.sp_QUICK_API_new_master_suppreq_add_NEW;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MATORIN_Core_API.Controllers.V2
{
    [ApiVersion("2")]
    [ApiExplorerSettings(GroupName = "v2")]
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class New_suppreqController : Controller
    {
        private readonly TestDBContext _context;
        private readonly ILogger _logger;
        private readonly KvorumContext _context_kvorum;

        public New_suppreqController(ILogger<New_suppreqController> logger, TestDBContext context , KvorumContext context_kvorum)
        {
            _context = context;

            _logger = logger;

            _context_kvorum = context_kvorum;
        }

        ///<summary>
        ///Заявка для жителя с корзиной.
        ///</summary>
        /// <remarks>
        /// Тестовый запрос:
        ///
        ///     POST /New_suppreq
        ///     
        /// {
        /// "suppRequest": {
        /// "AUTHOR": "Тестовый житель",
        /// "CLIENT": "Тестовый житель",
        /// "OBJECT": "г.Москва, ул.Верхняя, д.20, корп.1 (квартиры), кв.900",
        /// "PAYMENT_SUMM": "20000",
        /// "PHONE_NUMBER": "(988) 888-88-88",
        /// "ROOM": "",
        /// "STATUS": "",
        /// "SUPPLIER": "Домофония «Солярис»",
        /// "SUPPLIER_GUID": "372971AC-6D2D-4645-BB23-9091BB6770DA",
        /// "SUPPSERVICES": [
        /// {
        /// "COMMENT": "test test",
        /// "COMMENTS": "",
        /// "CUSTOM": "",
        /// "FILES": "http://31.3.22.233/Files/E7299074-8D0D-6E9F-4325-83940021C70A/d97b34ad-e71e-4128-bb84-5952f499abfe.jpeg,http://31.3.22.233/Files/E7299074-8D0D-6E9F-4325-83940021C70A/43277e67-ecd6-4961-839a-84a6f25223ff.jpeg",
        /// "SERVICE_COMMENT": "",
        /// "SERVICE_COST": "5000",
        /// "SERVICE_COUNT": "2",
        /// "SERVICE_CUSTOM": "",
        /// "SERVICE_END_COST": "10000",
        /// "SERVICE_GUID": "95540706-856D-42F8-8662-DEDAF0E95017",
        /// "SERVICE_NAME": "Лицензия для мобильных приложений «XIP Mobile» или «Video Entry» на 1 пользователя LIC/APP001 Установка и настройка лицензии LIC/APP001",
        /// "SERVICE_PERCENT": "",
        /// "SERVICE_SHOP_ID": "",
        /// "WORKBEGIN": "12 : 48",
        /// "WORKDATE": "18.08.2020",
        /// "WORKEND": ""
        /// },
        /// {
        ///"COMMENT": "test test",
        ///"COMMENTS": "",
        /// "CUSTOM": "",
        /// "FILES": "http://31.3.22.233/Files/E7299074-8D0D-6E9F-4325-83940021C70A/d97b34ad-e71e-4128-bb84-5952f499abfe.jpeg,http://31.3.22.233/Files/E7299074-8D0D-6E9F-4325-83940021C70A/43277e67-ecd6-4961-839a-84a6f25223ff.jpeg",
        /// "SERVICE_COMMENT": "",
        /// "SERVICE_COST": "5000",
        /// "SERVICE_COUNT": "2",
        /// "SERVICE_CUSTOM": "",
        /// "SERVICE_END_COST": "10000",
        /// "SERVICE_GUID": "95540706-856D-42F8-8662-DEDAF0E95017",
        /// "SERVICE_NAME": "Лицензия для мобильных приложений «XIP Mobile» или «Video Entry» на 1 пользователя LIC/APP001 Установка и настройка лицензии LIC/APP001",
        /// "SERVICE_PERCENT": "",
        /// "SERVICE_SHOP_ID": "",
        /// "WORKBEGIN": "12 : 48",
        /// "WORKDATE": "18.08.2020",
        /// "WORKEND": ""
        ///  }
        /// ],
        ///  "login": "221900",
        ///  "tokenID": "E7299074-8D0D-6E9F-4325-83940021C70A"
        /// }
        ///  }
        /// 
        /// </remarks>
        [HttpPost]
        public async Task<ActionResult<Rootobject_new_master_suppreq_add>> Post_New_suppreq([FromBody] sp_QUICK_API_new_master_suppreq_add_param param)
        {
            string IDs = "0";
            string guid = Guid.NewGuid().ToString();
            Rootobject_new_master_suppreq_add lrq = new Rootobject_new_master_suppreq_add();
            
            List<Params_New_slave_suppreq> olist = new List<Params_New_slave_suppreq>();
            int ObjectId=0;


            try
            {
                //Получаем OBJECT_ID  если он пустой МП житель
                if (param.suppRequest.OBJECT_ID != null)
                {
                    ObjectId = int.Parse(param.suppRequest.OBJECT_ID);
                }                
                else if  (param.suppRequest.OBJECT_ID == null)
                {
                    var obj_id = _context_kvorum.PER_SCORE.Where(x => x.SCORE_ID == param.suppRequest.LOGIN).Select(x => x.OBJECT_ID).FirstOrDefaultAsync();
                    
                    ObjectId = obj_id.Result;
                    
                    if (ObjectId == 0)
                    {

                        lrq = new Rootobject_new_master_suppreq_add
                        {
                            ResultData = new ResultData_new_master_suppreq_add
                            {
                                Result = "Fail",
                                ErrNo = "200.3",
                                ErrMsg = "Лицевой счет заведен не правильно.",
                                ID = "-1",
                                COUNT = "0"


                            }
                        };

                        return lrq;

                    }
                    
                }

                var RESPONSIBLE = await _context_kvorum.GET_RESPONSIBLES_BY_GROUP.FromSqlRaw("GET_RESPONSIBLES_BY_GROUP {0}", param.suppRequest.SUPPSERVICES[0].SERVICE_GUID).ToListAsync();
                
                string Login_id;

                if (RESPONSIBLE == null)
                {
                    Login_id = null;
                }
                else
                {

                    Login_id = RESPONSIBLE.Where(x => x.IS_MAIN == 1).Select(x => x.LOG_IN_ID.ToString()).FirstOrDefault();
                }

                var db = await _context.sp_QUICK_API_new_master_suppreq_add.FromSqlRaw("sp_QUICK_API_new_master_suppreq_add {0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10},{11},{12},{13},{14},{15},{16},{17},{18},{19},{20},{21},{22},{23},{24},{25}", param.suppRequest.TOKENID, param.suppRequest.LOGIN, guid, param.suppRequest.STATUS, param.suppRequest.AUTHOR, param.suppRequest.OBJECT, param.suppRequest.ROOM, param.suppRequest.CLIENT, param.suppRequest.SPECIALIST_ID, Login_id , param.suppRequest.PHONE_NUMBER, param.suppRequest.COMMENT, param.suppRequest.FILES, param.suppRequest.PAYMENT_SUMM, param.suppRequest.PAYED, param.suppRequest.SUPPLIER, param.suppRequest.COMMENTS, param.suppRequest.CUSTOM, param.suppRequest.WORKDATE, param.suppRequest.WORKBEGIN, param.suppRequest.WORKEND, param.suppRequest.SUPPLIER_GUID, ObjectId.ToString(), param.suppRequest.Entrance_Tex, param.suppRequest.Floor_Tex, param.suppRequest.request_type).ToListAsync();

                if (db.Count == 0)
                {

                    lrq = new Rootobject_new_master_suppreq_add
                    {
                        ResultData = new ResultData_new_master_suppreq_add
                        {
                            Result = "Fail",
                            ErrNo = "200.2",
                            ErrMsg = "Ошибка отправки заявки поставщику.",
                            ID = "-1",
                            COUNT = "0"


                        }
                    };

                    return lrq;

                }

                //------
                foreach (var i in db)
                {
                    IDs = i.ID.ToString();
                }
                foreach (var i in param.suppRequest.SUPPSERVICES)
                {

                    var dbs = await _context.sp_QUICK_API_new_slave_suppreq_add_NEW.FromSqlRaw("sp_QUICK_API_new_slave_suppreq_add {0},{1},{2},{3},{4},{5},{6},{7},{8},{9},{10}", i.SERVICE_GUID, i.SERVICE_NAME, i.SERVICE_COST, i.SERVICE_COUNT, i.SERVICE_END_COST, i.SERVICE_PERCENT, i.SERVICE_SHOP_ID, i.SERVICE_COMMENT, i.SERVICE_CUSTOM, guid, IDs).ToListAsync();



                    /*  olist.Add(new Params_New_slave_suppreq

                    {
                        COMMENT = i.COMMENT,
                        COMMENTS = i.COMMENTS,
                        CUSTOM = i.CUSTOM,
                        FILES = i.FILES,
                        MASTER_GUID = i.MASTER_GUID,
                        MASTER_ID = i.MASTER_ID,
                        SERVICE_COMMENT = i.SERVICE_COMMENT,
                        SERVICE_COST = i.SERVICE_COST,
                        SERVICE_COUNT
                    }
                        );*/
                }


                var ServicesOfRequest = "";
                for (int i = 0; i < param.suppRequest.SUPPSERVICES.Count(); i++)
                {
                    if (i == 0)
                    {
                        ServicesOfRequest = param.suppRequest.SUPPSERVICES[i].SERVICE_NAME; //suppservice[i].SERVICE_NAME;
                    }
                    else
                    {
                        ServicesOfRequest = ServicesOfRequest + ", " + param.suppRequest.SUPPSERVICES[i].SERVICE_NAME;
                    }
                }

                    var TextEmail = "Для Вас создана заявка № П-" + IDs + " по услуге «" + ServicesOfRequest + "»";



                    lrq = new Rootobject_new_master_suppreq_add
                    {
                        ResultData = new ResultData_new_master_suppreq_add
                        {
                            Result = "Success",
                            ErrNo = "0",
                            ID = IDs,
                            COUNT = param.suppRequest.SUPPSERVICES.Count().ToString(),
                            ErrMsg = "Ваша заявка № П-" + IDs + " успешно отправлена."

                        }
                    };

                    SendEmailForRequest(TextEmail, "", -1, 2, 856, guid);

                    return lrq;

                

            }
            catch (Exception e)
            {
                lrq = new Rootobject_new_master_suppreq_add
                {
                    ResultData = new ResultData_new_master_suppreq_add
                    {
                        Result = "Fail",
                        ErrNo = "666",
                        ErrMsg = e.Message

                    }
                };

                return lrq;



            }


        }

        private int SendEmailForRequest(string text, string EMAIL_ADRESS, int inserted_Requestid, int REQUEST_STATUS, int lgId, string ReqGuid = null)
        {
            string RequestPage = "/Supplier_Admin/CreateDispRequest.aspx";
            string EMAIL_GUID = Guid.NewGuid().ToString();

            string BASE_URL = "upravbot.ru";

            string REQUEST_LINK = Request.Scheme + "://" + BASE_URL + RequestPage + "?eml=" + EMAIL_GUID;

            try
            {
               




                var dbs =  _context_kvorum.Send_Mail_To_Responsibles.FromSqlRaw("Send_Mail_To_Responsibles {0},{1},{2},{3},{4},{5},{6},{7},{8}", text, REQUEST_LINK, null , inserted_Requestid , REQUEST_STATUS, EMAIL_GUID , lgId, "Диспетчер поставщика", ReqGuid).ToList();

                return dbs.Count();
            }
            catch (Exception e)
            {
                e.Message.ToString();
                return -35;
            }

        }
    }
}
