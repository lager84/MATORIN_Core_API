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

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MATORIN_Core_API.Controllers.v2
{
    [ApiVersion("2")]
    [ApiExplorerSettings(GroupName = "v2")]
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class Insert_Tinkoff_PayController : Controller
    {
        private readonly TestDBContext _context;
        private readonly ILogger _logger;

        public Insert_Tinkoff_PayController(ILogger<Insert_Tinkoff_PayController> logger, TestDBContext context)
        {
            _context = context;

            _logger = logger;
        }



        /// <summary>
        /// ApplePay добавление информации о платеже.
        /// </summary>
        /// <remarks>
        /// Тестовый запрос:
        ///
        ///             {
        ///             "success":"True" ,
        ///             "errorCode": "" ,
        ///             "terminalKey": "1587371806007DEMO" ,
        ///            "status" : "CONFIRMED",
        ///            "paymentId": "364040268" ,
        ///            "orderId": "221900_1605550160.594044" ,
        ///            "amount": "1000" ,
        ///            "paymentURL": "ApplePay" ,
        ///            "tokenID": "E7299074-8D0D-6E9F-4325-83940021C70A",
        ///            "f_amount": "10.00" ,
        ///            "e_amount": "10.00" ,
        ///            "req_id": "" ,
        ///            "obj": "г.Москва, ул.Верхняя, д.20, корп.1 (квартиры), кв.900",
        ///            "login": "221900",
        ///            "msg": "" ,
        ///            "details": "",
        ///            "shop_id": "402068",
        ///            "pay_guid": "111111111test"
        /// 
        /// </remarks>
        // POST api/<controller>
        [HttpPost]
        public async Task<ActionResult<Rootobject_Insert_Tinkoff_Pay>> PostInsert_Tinkoff_Pay ([FromBody]Params_Insert_Tinkoff_Pay param)
        {
            Rootobject_Insert_Tinkoff_Pay lrq = new Rootobject_Insert_Tinkoff_Pay();

            try
            {
                var db = await _context.usp_Insert_Tinkoff_Pay.FromSqlRaw("usp_Insert_Tinkoff_Pay_Request {0}, {1}, {2}, {3}, {4}, {5}, {6}, {7}, {8}, {9}, {10}, {11}, {12}, {13}, {14}, {15}, {16}, {17}", param.success, param.errorCode, param.terminalKey, param.status, param.paymentId, param.orderId, param.amount, param.paymentURL, param.tokenID, param.f_amount, param.e_amount, param.req_id, param.obj, param.login, param.msg, param.details, param.shop_id, param.pay_guid).ToListAsync();

                if (db.Count == 0)
                {
                    lrq = new Rootobject_Insert_Tinkoff_Pay
                    {
                        ResultData = new Resultdata_Insert_Tinkoff_Pay
                        {
                            Result = "Fail",
                            ErrNo = "200.2",
                            ErrMsg = "Ошибка вставки данных о платеже.",
                        }
                    };
                    return lrq;
                }
                if (db.Count > 0)
                {
                    lrq = new Rootobject_Insert_Tinkoff_Pay
                    {
                        ResultData = new Resultdata_Insert_Tinkoff_Pay
                        {
                            Result = "Success",
                            ErrNo = "0",
                            ErrMsg = "Данные успешно внесены.",
                            ID = param.paymentId
                        }
                    };
                    return lrq;
                }

                else
                {
                    lrq = new Rootobject_Insert_Tinkoff_Pay
                    {
                        ResultData = new Resultdata_Insert_Tinkoff_Pay
                        {
                            Result = "Fail",
                            ErrNo = "700.4",
                            ErrMsg = "Ошибка вставки."
                        }
                    };
                    return lrq;
                }
               
            }
            catch (Exception e)
            {
                lrq = new Rootobject_Insert_Tinkoff_Pay
                {
                    ResultData = new Resultdata_Insert_Tinkoff_Pay
                    {
                        Result = "Fail",
                        ErrNo = "666",
                        ErrMsg = e.Message
                    }
                };
                return lrq;
            }
        }

       
    }
}
