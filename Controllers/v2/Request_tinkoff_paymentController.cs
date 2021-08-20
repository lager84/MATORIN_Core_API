using MATORIN_Core_API.Models;
using MATORIN_Core_API.Models.V2;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;


// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MATORIN_Core_API.Controllers.Request_tinkoff_payment2.V2
{
    [ApiVersion("2")]
    [ApiExplorerSettings(GroupName = "v2")]
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class Request_tinkoff_paymentController : Controller
    {

        private readonly TestDBContext _context;
        private readonly ILogger _logger;
        private readonly IHttpClientFactory _clientFactory;


        public Request_tinkoff_paymentController(ILogger<Request_tinkoff_paymentController> logger,TestDBContext context, IHttpClientFactory clientFactory)
        {
            _context = context;

            _logger = logger;

            _clientFactory = clientFactory;
        }





        ///<summary>
        ///Получение ссылки на оплату Тенькоф.
        ///</summary>
        /// <remarks>
        /// 
        /// {
        /// 
        /// "e_amount":"1025.43",
        /// "f_amount":"1008.0",
        /// "login":"221900",
        /// "obj":"г.Москва, ул.Верхняя, д.20, корп.1 (квартиры), кв.900",
        /// "pay_guid":"5384FE94-46AF-4B87-8AA6-7073A13F915C",
        /// "req_id":"",
        /// "tokenID":"E7299074-8D0D-6E9F-4325-83940021C70A"
        /// 
        /// }
        /// 
        /// 
        /// </remarks>
    [HttpPost]
        public async Task<ActionResult<Rootobject_sp_QUICK_API_get_shopID>> Post_get_shopID([FromBody] sp_QUICK_API_get_shopID_param param)
        {

            // Пример Логирования какое хочешь
            //  _logger.LogInformation($"{Request.Scheme} , {Request.GetDisplayUrl().ToString()}, {param.login}, {param.pass}, {param.device_id}"); _logger.LogTrace($"{Request.Scheme} , {Request.GetDisplayUrl().ToString()}, {param.login}, {param.pass}, {param.device_id}");




            Rootobject_sp_QUICK_API_get_shopID lrq = new Rootobject_sp_QUICK_API_get_shopID();
            string ShopId ="";
            int e_amount_, f_amount_, fee;

            try {

                var db = await _context.sp_QUICK_API_get_shopID.FromSqlRaw("sp_QUICK_API_get_shopID {0} , {1}, {2} , {3}", param.tokenID , param.login, param.obj, param.pay_guid).ToListAsync();

                if (db.Count == 0)
                {
                    lrq = new Rootobject_sp_QUICK_API_get_shopID
                    {
                        ResultData = new ResultData_get_shopID
                        { 
                            Result = "Fail",
                            ErrNo = "800.1",
                            ErrMsg = "Оплата по Вашему адресу временно отсутствует."
                        }

                    };

                    return lrq;
                }
                   


                    foreach (var i in db)
                {

                    ShopId = i.SHOP_ID;
                    
                }
             

            }
            catch(Exception e)
            {

                lrq = new Rootobject_sp_QUICK_API_get_shopID
                {
                    ResultData = new ResultData_get_shopID { 
                   
                        Result = "Fail",
                        ErrNo = "666",
                        ErrMsg = e.Message,
                        
                }
                };
                return lrq;
            }

            f_amount_ = Get_kops(param.f_amount);
            e_amount_ = Get_kops(param.e_amount);
            fee = e_amount_ - f_amount_;

       

            try
            {
                //Tinkoff

                Tinkoff_json tjson = new Tinkoff_json();
                tjson.TerminalKey = "1543488954254";
                tjson.Amount = e_amount_.ToString();
                tjson.OrderId = param.login + "_" + DateTime.Now.Ticks.ToString();

                if (ShopId == "521093" || ShopId == "521094")
                {
                    tjson.Shops = new Shops[]
                    { new Shops
                {
                    ShopCode = ShopId,
                    Amount = e_amount_.ToString(),                   
                    Name = "Оплата ЖКУ"
                }

                    };
                }
                else
                {
                    tjson.Shops = new Shops[]
                   { new Shops
                {
                    ShopCode = ShopId,
                    Amount = e_amount_.ToString(),
                    Fee = fee.ToString(),
                    Name = "Оплата ЖКУ"
                }

                   };
                }

                HttpClient client = _clientFactory.CreateClient("Tinkoff");

               

                var json = JsonConvert.SerializeObject(tjson);
                var data = new StringContent(json, Encoding.UTF8, "application/json");


                var response = await client.PostAsync("Init" , data);
                string result = response.Content.ReadAsStringAsync().Result;
                var jsonr = JsonConvert.DeserializeObject<Tinkoff_respose>(result);

                if (jsonr.Success == true)
                {
                    lrq = new Rootobject_sp_QUICK_API_get_shopID
                    {
                        ResultData = new ResultData_get_shopID
                        {

                            Result = "Success",
                            ErrNo = "0",
                            ErrMsg = "Успешный запрос на оплату",
                            URL = jsonr.PaymentURL,

                            Success = jsonr.Success.ToString(),
                            ErrorCode = jsonr.ErrorCode,
                            TerminalKey = jsonr.TerminalKey,
                            Status = jsonr.Status,
                            PaymentId = jsonr.PaymentId,
                            OrderId = jsonr.OrderId,
                            Amount = jsonr.Amount,
                            PaymentURL = jsonr.PaymentURL


                        }
                    };
                }
                else
                {
                    lrq = new Rootobject_sp_QUICK_API_get_shopID
                    {
                        ResultData = new ResultData_get_shopID
                        {

                            Result = "Fail",
                            ErrNo = "800.2",
                            ErrMsg = jsonr.Message + " " + jsonr.Details,
                            URL = "",

                            Success = jsonr.Success.ToString(),
                            ErrorCode = jsonr.ErrorCode,
                            msg = jsonr.Message,
                            details = jsonr.Details,
                           
                        }
                    };
                }

                var inTin = new Insert_Tinkoff_param
                {
                    Success = jsonr.Success.ToString(),
                    ErrorCode = jsonr.ErrorCode,
                    TerminalKey = jsonr.TerminalKey,
                    Status = jsonr.Status,
                    PaymentId = jsonr.PaymentId,
                    OrderId = jsonr.OrderId,
                    Amount = jsonr.Amount,
                    PaymentURL = jsonr.PaymentURL,
                    tokenID = param.tokenID,
                    f_amount = param.f_amount,
                    e_amount = param.e_amount,
                    req_id = param.req_id,
                    obj = param.obj,
                    login = param.login,
                    msg = jsonr.Message,
                    details = jsonr.Details,
                    shop_id = ShopId,
                    pay_guid = param.pay_guid
                };

                if (Insert_Tinkoff_Pay_Request(inTin)==false)
                {
                    lrq = new Rootobject_sp_QUICK_API_get_shopID
                    {
                        ResultData = new ResultData_get_shopID
                        {

                            Result = "Fail",
                            ErrNo = "800.5",
                            ErrMsg = "Ошибка записи транзакции в журнал. Попробуйте повторить попытку позже.",
                            URL = "",
                        }
                    };
                }


                return lrq;

            }
            catch (Exception e)
            {

                lrq = new Rootobject_sp_QUICK_API_get_shopID
                {
                    ResultData = new ResultData_get_shopID
                    {

                        Result = "Fail",
                        ErrNo = "800.3",
                        ErrMsg = e.Message.ToString(),
                        URL = "",

                       

                    }
                };

                return lrq;
            }


        }

        // [ApiExplorerSettings(IgnoreApi = true)]
        private int Get_kops(String rblkops)
        {
            String rbl, kops;
            rblkops = rblkops.Replace(',', '.');
            if (rblkops.Contains('.'))
            {
                rbl = rblkops.Split('.')[0];
                kops = rblkops.Split('.')[1];
                if (kops.Length == 1)
                {
                    kops = kops + "0";
                }
            }
            else
            {
                rbl = rblkops;
                kops = "00";
            }
            return int.Parse(rbl + kops);
        }

        // [ApiExplorerSettings(IgnoreApi = true)]
        private Boolean Insert_Tinkoff_Pay_Request(Insert_Tinkoff_param param)
        {
            try { 
            var idb =  _context.usp_Insert_Tinkoff_Pay_Request.FromSqlRaw("usp_Insert_Tinkoff_Pay_Request {0} , {1}, {2}, {3}, {4}, {5}, {6}, {7}, {8}, {9}, {10}, {11}, {12}, {13}, {14}, {15}, {16}, {17}", param.Success, param.ErrorCode, param.TerminalKey, param.Status, param.PaymentId, param.OrderId, param.Amount, param.PaymentURL, param.tokenID, param.f_amount, param.e_amount, param.req_id, param.obj, param.login, param.msg, param.details, param.shop_id, param.pay_guid  ).ToListAsync();

                return true;
                
                }
            catch(Exception)
            {
                return false;
            }
        }

    }
}
