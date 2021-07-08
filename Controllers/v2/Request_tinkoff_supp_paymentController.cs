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

namespace MATORIN_Core_API.Controllers.Request_tinkoff_supp_payment.V2
{
    [ApiVersion("2")]
    [ApiExplorerSettings(GroupName = "v2")]
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class Request_tinkoff_supp_paymentController : Controller
    {

        private readonly TestDBContext _context;
        private readonly ILogger _logger;
        private readonly IHttpClientFactory _clientFactory;



        public Request_tinkoff_supp_paymentController(ILogger<Request_tinkoff_supp_paymentController> logger,TestDBContext context, IHttpClientFactory clientFactory)
        {
            _context = context;

            _logger = logger;

            _clientFactory = clientFactory;
        }





        ///<summary>
        ///Оплата заявок магазина и ТЭО.
        ///</summary>
        /// <remarks>
        /// 
        /// {
        /// 
        /// 
        /// "e_amount":"9.00",
        /// "login":"221900",
        /// "obj":"г.Москва, ул.Верхняя, д.20, корп.1 (квартиры), кв.900",
        /// "pay_guid":"587652d5-bae3-4ef4-a9ba-0a619f0d6a21", (рандомный guid, генерируется на стороне клиента)
        /// "req_quid":"033d6528-ab04-40ba-a1d9-67d615811432",
        /// "supp_guid":"189A2BF3-6E1D-41EC-AC2F-B3A68BCC9940",
        /// "tokenID":"E7299074-8D0D-6E9F-4325-83940021C70A"
        /// 
        /// 
        /// }
        /// 
        /// </remarks>
        [HttpPost]
        public async Task<ActionResult<Rootobject_get_supp_shopID>> Post_get_supp_shopID([FromBody] sp_QUICK_API_get_supp_shopID_param param)
        {

            // Пример Логирования какое хочешь
            //  _logger.LogInformation($"{Request.Scheme} , {Request.GetDisplayUrl().ToString()}, {param.login}, {param.pass}, {param.device_id}"); _logger.LogTrace($"{Request.Scheme} , {Request.GetDisplayUrl().ToString()}, {param.login}, {param.pass}, {param.device_id}");




            Rootobject_get_supp_shopID lrq = new Rootobject_get_supp_shopID();
            String shopID = "";
            int e_amount_, fee, feepercent = 0;
            

            try {

                var db = await _context.sp_QUICK_API_get_supp_shopID.FromSqlRaw("sp_QUICK_API_get_supp_shopID {0}, {1}", param.supp_guid, param.req_quid ).ToListAsync();

                if (db.Count == 0)
                {
                    lrq = new Rootobject_get_supp_shopID
                    {
                        ResultData = new ResultData_get_supp_shopID { 
                            Result = "Fail",
                            ErrNo = "800.1",
                            ErrMsg = "Оплата по Вашему адресу временно отсутствует."
                        }

                    };

                    return lrq;
                }
                   


                    foreach (var i in db)
                {


                    shopID = i.SHOP_ID;
                    feepercent = Int32.Parse(Convert.ToInt32(i.FEE).ToString());

                }
                

                
                
            }
            catch(Exception e)
            {

                lrq = new Rootobject_get_supp_shopID
                {
                    ResultData = new ResultData_get_supp_shopID { 
                   
                        Result = "Fail",
                        ErrNo = "666",
                        ErrMsg = e.Message,
                    }
                };
                return lrq;
            }


            e_amount_ = Get_kops(param.e_amount);          
            double perc = 0;
            perc = Convert.ToDouble(feepercent) / 100.00;
            fee = (int)Math.Round(Convert.ToDouble(e_amount_) * perc, 0, MidpointRounding.AwayFromZero);

            try
            {
                Tinkoff_json tjson = new Tinkoff_json();
                tjson.TerminalKey = "1543488954254";
                tjson.Amount = e_amount_.ToString();
                tjson.OrderId = param.login + "_" + DateTime.Now.Ticks.ToString();
                tjson.Shops = new Shops[]
                { new Shops
                {
                    ShopCode = shopID,
                    Amount = e_amount_.ToString(),
                    Fee = fee.ToString(),
                    Name = "Оплата ЖКУ"
                }

                };

                HttpClient client = _clientFactory.CreateClient("Tinkoff");

                var json = JsonConvert.SerializeObject(tjson);
                var data = new StringContent(json, Encoding.UTF8, "application/json");


                var response = await client.PostAsync("Init", data);
                string result = response.Content.ReadAsStringAsync().Result;
                var jsonr = JsonConvert.DeserializeObject<Tinkoff_respose>(result);

                if (jsonr.Success == true)
                {
                    lrq = new Rootobject_get_supp_shopID
                    {
                        ResultData = new ResultData_get_supp_shopID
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
                    lrq = new Rootobject_get_supp_shopID
                    {
                        ResultData = new ResultData_get_supp_shopID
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
                    f_amount = param.e_amount,
                    e_amount = param.e_amount,
                    req_id = param.req_quid,
                    obj = param.obj,
                    login = param.login,
                    msg = jsonr.Message,
                    details = jsonr.Details,
                    shop_id = shopID,
                    pay_guid = param.pay_guid
                };

                if (Insert_Tinkoff_Pay_Request(inTin) == false)
                {
                    lrq = new Rootobject_get_supp_shopID
                    {
                        ResultData = new ResultData_get_supp_shopID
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

                lrq = new Rootobject_get_supp_shopID
                {
                    ResultData = new ResultData_get_supp_shopID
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

        private Boolean Insert_Tinkoff_Pay_Request(Insert_Tinkoff_param param)
        {
            try
            {
                var idb = _context.usp_Insert_Tinkoff_Pay_Request.FromSqlRaw("usp_Insert_Tinkoff_Pay_Request {0} , {1}, {2}, {3}, {4}, {5}, {6}, {7}, {8}, {9}, {10}, {11}, {12}, {13}, {14}, {15}, {16}, {17}", param.Success, param.ErrorCode, param.TerminalKey, param.Status, param.PaymentId, param.OrderId, param.Amount, param.PaymentURL, param.tokenID, param.f_amount, param.e_amount, param.req_id, param.obj, param.login, param.msg, param.details, param.shop_id, param.pay_guid).ToListAsync();

                return true;

            }
            catch (Exception)
            {
                return false;
            }
        }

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

    }
}
