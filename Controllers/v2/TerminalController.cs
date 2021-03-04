using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using MATORIN_Core_API.Models.v2;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace MATORIN_Core_API.Controllers.v2
{


    [ApiVersion("2")]
    [ApiExplorerSettings(GroupName = "v2")]
    [Authorize]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class TerminalController : Controller
    {
        private readonly IHttpClientFactory _clientFactory;

        public TerminalController(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }


        // GET: api/<controller>
        [HttpGet]
        public async Task<ActionResult<string>>TerminalGet()
        {

            //  var request = new HttpRequestMessage(HttpMethod.Get,
            // "/tun_info");

          

            HttpClient client = _clientFactory.CreateClient("Terminal");
                       

            var response = await client.GetStringAsync("/tun_info");



            // var response = await client.SendAsync(request);

            return Content(response, "application/json");
        }

       

        // POST api/<controller>
        [HttpPost]
        public async Task<ActionResult<string>>Post_terminal([FromBody]Params_terminal param)
        {

            var json = JsonConvert.SerializeObject(param);
            var data = new StringContent(json, Encoding.UTF8, "application/json");

            var request = new HttpRequestMessage(HttpMethod.Post,
             "/do_make");

         

            HttpClient client = _clientFactory.CreateClient("Terminal");


            var response = await client.PostAsync(request.RequestUri , data);

            string result = response.Content.ReadAsStringAsync().Result;

            // var response = await client.SendAsync(request);

            return Content(result, "application/json");
        }

        
    }
}
