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
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;


// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MATORIN_Core_API.Controllers.New_pass.V2
{
    [ApiVersion("2")]
    [ApiExplorerSettings(GroupName = "v2")]
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class New_passController : Controller
    {

        private readonly TestDBContext _context;
        private readonly ILogger _logger;
        private readonly KvorumContext _kvorumContext;
        private readonly IHttpClientFactory _clientFactory;



        public New_passController(ILogger<New_passController> logger,TestDBContext context, KvorumContext kvorumContext, IHttpClientFactory clientFactory)
        {
            _context = context;

            _kvorumContext = kvorumContext;

            _logger = logger;

            _clientFactory = clientFactory;

        }





        ///<summary>
        ///Пропуск.
        ///</summary>
        /// <remarks>
        /// 
        /// {
        /// 
        /// "AUTHOR":"Житель УправБотович",
        /// "CLIENT":"Житель УправБотович",
        /// "DATE_FROM":"07.04.2021",
        /// "DATE_TO":"25.08.2017",
        /// "FILES":"http://31.3.22.226:12480/Files/E7299074-8D0D-6E9F-4325-83940021C70A/5cbd04dd-3657-42a4-ab78-52db2ac0895b.jpeg",
        /// "OBJECT":"г.Москва, ул.Верхняя, д.20, корп.1 (квартиры), кв.900",
        /// "PASSES":[{"CAR_MODEL":"","CAR_NUMBER":"","CAR_PARKING_NUMBER":"","CAR_TYPE":"собственника","NAME":"Иванушка","PARKING_TYPE":"","PERSON_CAR":"1","login":"","phone":"8800000888","tokenID":"9"},{"CAR_MODEL":"феррарррри","CAR_NUMBER":"111111","CAR_PARKING_NUMBER":"","CAR_TYPE":"собственника","NAME":"","PARKING_TYPE":"-","PERSON_CAR":"2","login":"","phone":"8800000888","tokenID":"10"}],"PASS_FOR":"собственника","PASS_TYPE":"Постоянный","ROOM":"900","STATUS":"","comment":"","login":"221900","phone":"8800000888","tokenID":"E7299074-8D0D-6E9F-4325-83940021C70A"}"
        ///
        /// }
        /// 
        /// </remarks>
        [HttpPost]
        public async Task<ActionResult<Rootobject_sp_QUICK_API_new_master_pass_add>> Post_New_pass([FromBody] PassRequest_param param)
        {

            // Пример Логирования какое хочешь
            //  _logger.LogInformation($"{Request.Scheme} , {Request.GetDisplayUrl().ToString()}, {param.login}, {param.pass}, {param.device_id}"); _logger.LogTrace($"{Request.Scheme} , {Request.GetDisplayUrl().ToString()}, {param.login}, {param.pass}, {param.device_id}");



           

            string GUID = Guid.NewGuid().ToString();
            int COUNTs = 0;
            Rootobject_sp_QUICK_API_new_master_pass_add lrq = new Rootobject_sp_QUICK_API_new_master_pass_add();
           // List<PASSES_array> olist = new List<PASSES_array>();

            try {

                //if (param.PassRequest.login == "221900")
               // {
                    var db_new = await _kvorumContext.sp_Get_object_by_LC_for_pass.FromSqlRaw("sp_Get_object_by_LC_for_pass {0}", param.PassRequest.login).AsNoTracking().ToListAsync();

                    
                    if (db_new.Count == 0)
                    {
                        lrq = new Rootobject_sp_QUICK_API_new_master_pass_add
                        {
                            ResultData = new Resultdata_sp_QUICK_API_new_master_pass_add
                            {
                                Result = "Fail",
                                ErrNo = "200.2",
                                ErrMsg = "Ошибка нет такого лс."
                            }

                        };

                        return lrq;
                    }
                    //Добавляем коментарий
                   
                    StringBuilder comment = new StringBuilder();
                    if (param.PassRequest.PASSES[0].CAR_TYPE != "")
                        comment.AppendLine("Для кого: " + param.PassRequest.PASSES[0].CAR_TYPE);
                    if (param.PassRequest.DATE_FROM != "")
                        comment.AppendLine();
                    if (param.PassRequest.DATE_FROM != "")
                        comment.AppendLine("С: " + param.PassRequest.DATE_FROM);
                    comment.AppendLine("По: " + param.PassRequest.DATE_TO);
                    if (param.PassRequest.DATE_TO != "")
                        comment.AppendLine();
                    if (param.PassRequest.comment != "")
                        comment.AppendLine("Комментарий: " + param.PassRequest.comment);
                    comment.AppendLine();

                    foreach (var c in param.PassRequest.PASSES)
                    {
           
                        if (c.NAME != "")
                            comment.AppendLine("ФИО: " +  c.NAME);
                        if (c.phone != "")
                            comment.AppendLine("Телефон: " + c.phone);
                        if (c.CAR_MODEL != "")
                            comment.AppendLine("Марка автомобиля: " + c.CAR_MODEL);
                        if (c.CAR_NUMBER != "")
                            comment.AppendLine("Номер автомобиля: " + c.CAR_NUMBER);
                        if (c.PARKING_TYPE != "")
                            comment.AppendLine("Тип парковки: " + c.PARKING_TYPE);
                        if (c.CAR_PARKING_NUMBER != "")
                            comment.AppendLine("Номер парковки: " + c.CAR_PARKING_NUMBER);
                        comment.AppendLine();

                    };

                

                    var db_add_request = await _context.sp_QUICK_API_new_request_add2.FromSqlRaw("sp_QUICK_API_new_request_add2 {0} , {1} , {2} , {3} , {4} , {5} , {6}, {7} , {8} , {9}", param.PassRequest.tokenID, null, db_new[0].PHONE, comment.ToString(), "490f9fea-db91-a9a4-4325-80f9006e94cc", param.PassRequest.FILES, "1900-01-01 00:00:00.000", "00:00:00.0000000", "00:00:00.0000000", "" ).AsNoTracking().ToListAsync();

                    if(db_add_request.Count == 0)
                    {
                        lrq = new Rootobject_sp_QUICK_API_new_master_pass_add
                        {
                            ResultData = new Resultdata_sp_QUICK_API_new_master_pass_add
                            {
                                Result = "Fail",
                                ErrNo = "200.1",
                                ErrMsg = "Ошибка добавления заявки"
                            }

                        };

                        return lrq;
                    }

                    var rquestId = await _kvorumContext.REQUEST.FirstOrDefaultAsync(x => x.MOBILE_NUMBER == db_add_request[0].NUMBER.ToString());

                    var sdb = await _kvorumContext.Database.ExecuteSqlRawAsync("INSERT_SERVICE_SUPER {0},{1},{2},{3},{4},{5}", rquestId.REQUEST_ID, null, "1.00", 0, null, db_new[0].SERVICE_GUID);

                    var RESPONSIBLE = await _kvorumContext.GET_RESPONSIBLES_BY_GROUP.FromSqlRaw("GET_RESPONSIBLES_BY_GROUP {0}", db_new[0].SERVICE_GUID).ToListAsync();

                    var RESPONSIBLE_LOGIN = RESPONSIBLE.Where(c => c.IS_MAIN == 1).Select(l => l.LOG_IN_ID).FirstOrDefault();

                    if (RESPONSIBLE_LOGIN != 0 && rquestId != null)
                    {
                        rquestId.RESPONSIBLE_ID = Convert.ToInt32(RESPONSIBLE_LOGIN);

                        await _kvorumContext.SaveChangesAsync();
                    }

                    lrq = new Rootobject_sp_QUICK_API_new_master_pass_add
                    {
                        ResultData = new Resultdata_sp_QUICK_API_new_master_pass_add
                        {
                            Result = "Success",
                            ErrNo = "0",
                            ErrMsg = "Ваша заявка № " + db_add_request[0].NUMBER + " успешно отправлена.",
                            ID = db_add_request[0].NUMBER,
                            COUNT = COUNTs.ToString()
                        }
                    };
                    


                    return lrq;


                    
              //  }

                    
                //else
                //{

                //    var db = await _context.sp_QUICK_API_new_master_pass_add_Result.FromSqlRaw("sp_QUICK_API_new_master_pass_add {0} , {1}, {2}, {3} , {4}, {5}, {6}, {7}, {8}, {9}, {10}, {11}, {12}, {13}, {14}", param.PassRequest.tokenID, param.PassRequest.login, GUID, param.PassRequest.STATUS, param.PassRequest.AUTHOR, param.PassRequest.OBJECT, param.PassRequest.ROOM, param.PassRequest.CLIENT, param.PassRequest.phone, param.PassRequest.comment, param.PassRequest.FILES, param.PassRequest.PASS_FOR, param.PassRequest.PASS_TYPE, param.PassRequest.DATE_FROM, param.PassRequest.DATE_TO).ToListAsync();

                //    if (db.Count == 0)
                //    {
                //        lrq = new Rootobject_sp_QUICK_API_new_master_pass_add
                //        {
                //            ResultData = new Resultdata_sp_QUICK_API_new_master_pass_add
                //            {
                //                Result = "Fail",
                //                ErrNo = "200.2",
                //                ErrMsg = "Ошибка отправки заказа на допуск."
                //            }

                //        };

                //        return lrq;
                //    }



                //    foreach (var i in db)
                //    {


                //        foreach (var s in param.PassRequest.PASSES)
                //        {
                //            var dbs = await _context.sp_QUICK_API_new_slave_pass_add_Result.FromSqlRaw("sp_QUICK_API_new_slave_pass_add {0} , {1}, {2}, {3} , {4}, {5}, {6}, {7}, {8}, {9}, {10}, {11}", i.ID, s.tokenID, s.login, GUID, s.PERSON_CAR, s.NAME, s.CAR_MODEL, s.CAR_NUMBER, s.PARKING_TYPE, s.CAR_PARKING_NUMBER, s.CAR_TYPE, s.phone).ToListAsync();
                //            COUNTs++;
                //        }


                //        lrq = new Rootobject_sp_QUICK_API_new_master_pass_add
                //        {
                //            ResultData = new Resultdata_sp_QUICK_API_new_master_pass_add
                //            {
                //                Result = "Success",
                //                ErrNo = "0",
                //                ErrMsg = "Ваша заявка № " + i.ID + " успешно отправлена.",
                //                ID = i.ID.ToString(),
                //                COUNT = COUNTs.ToString()
                //            }



                //        };


                //        //---Отправка на почту
                //        try
                //        {
                //            var send = await _context.sp_Send_Mail_New_Pass_Request_Result.FromSqlRaw("sp_Send_Mail_New_Pass_Request {0} , {1} ", "", i.ID).ToListAsync();
                //        }
                //        catch (Exception e)
                //        {

                //            lrq = new Rootobject_sp_QUICK_API_new_master_pass_add
                //            {
                //                ResultData = new Resultdata_sp_QUICK_API_new_master_pass_add
                //                {

                //                    Result = "Fail send mail",
                //                    ErrNo = "-1",
                //                    ErrMsg = e.Message,
                //                }
                //            };
                //            return lrq;
                //        }
                //        //--------------------------------------------

                //    }

                //    return lrq;

                //}

            }
            catch(Exception e)
            {

                lrq = new Rootobject_sp_QUICK_API_new_master_pass_add
                { 
                ResultData = new Resultdata_sp_QUICK_API_new_master_pass_add{ 
                   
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
